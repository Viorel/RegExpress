using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;


namespace PocketRegexPlugin;

sealed partial class Subengine( Options options ) : RegexSubengine
{
    static readonly LazyData<(bool PR_BYTES, bool PR_UCP), FeatureMatrix> LazyFeatureMatrix = new( d => BuildFeatureMatrix( d.PR_BYTES, d.PR_UCP ) );

    public override RegexEngineCapabilityEnum GetCapabilities( )
    {
        return RegexEngineCapabilityEnum.None;
    }

    public override SyntaxOptions GetSyntaxOptions( )
    {
        FeatureMatrix fm = LazyFeatureMatrix.GetValue( (options.PR_BYTES, options.PR_UCP) );

        return new SyntaxOptions
        {
            Literal = options.PR_LITERAL,
            XLevel = options.PR_EXTENDED_MORE ? XLevelEnum.xx : options.PR_EXTENDED ? XLevelEnum.x : XLevelEnum.none,
            FeatureMatrix = fm,
        };
    }

    public override RegexMatches GetMatches( ICancellable cnc, string pattern, string text )
    {
        Int32? PR_MAX_NESTING = ValidationUtilities.ParseInt32( "PR_MAX_NESTING", options.PR_MAX_NESTING );
        UInt64? PR_STEP_LIMIT = ValidationUtilities.ParseUInt64( "PR_STEP_LIMIT", options.PR_STEP_LIMIT );

        using ProcessHelper ph = new( GetWorkerExePath( ) );

        ph.AllEncoding = EncodingEnum.UTF8;

        ph.BinaryWriter = bw =>
        {
            bw.Write( (byte)'b' );

            bw.Write( pattern );
            bw.Write( text );

            bw.Write( Convert.ToByte( options.PR_CASELESS ) );
            bw.Write( Convert.ToByte( options.PR_MULTILINE ) );
            bw.Write( Convert.ToByte( options.PR_DOTALL ) );
            bw.Write( Convert.ToByte( options.PR_EXTENDED ) );
            bw.Write( Convert.ToByte( options.PR_EXTENDED_MORE ) );
            bw.Write( Convert.ToByte( options.PR_NO_CAPTURE ) );
            bw.Write( Convert.ToByte( options.PR_UNGREEDY ) );
            bw.Write( Convert.ToByte( options.PR_DUPNAMES ) );
            bw.Write( Convert.ToByte( options.PR_UCP ) );
            bw.Write( Convert.ToByte( options.PR_BYTES ) );
            bw.Write( Convert.ToByte( options.PR_ANCHORED ) );
            bw.Write( Convert.ToByte( options.PR_DOLLAR_END ) );
            bw.Write( Convert.ToByte( options.PR_LITERAL ) );

            bw.Write( Convert.ToByte( options.use_matching_flags ) );
            bw.Write( Convert.ToByte( options.PR_AT_START ) );
            bw.Write( Convert.ToByte( options.PR_NOT_EMPTY ) );
            bw.Write( Convert.ToByte( options.PR_NOT_EMPTY_AT_START ) );
            bw.Write( Convert.ToByte( options.PR_NOT_BOL ) );
            bw.Write( Convert.ToByte( options.PR_NOT_EOL ) );

            bw.WriteOptional( PR_MAX_NESTING );
            bw.WriteOptional( PR_STEP_LIMIT );

            bw.Write( (byte)'e' );
        };

        if( !ph.Start( cnc ) ) return RegexMatches.Empty;

        if( !string.IsNullOrWhiteSpace( ph.Error ) ) throw new Exception( AdjustErrorMessage( ph.Error, pattern ) );

        BinaryReader br = ph.BinaryReader;

        List<IMatch> matches = [];
        Utf8IndexConverter index_converter = new( text );
        SimpleTextGetter stg = new( text );
        Dictionary<int, string> names = [];

        if( br.ReadByte( ) != 'b' ) throw new Exception( "Invalid response." );

        bool done = false;

        while( !done )
        {
            if( cnc.IsCancellationRequested ) break;

            switch( br.ReadByte( ) )
            {
            case (byte)'n':
            {
                Int32 name_count = br.ReadInt32( );
                for( int i = 0; i < name_count; ++i )
                {
                    int group_index = br.ReadInt32( );
                    string name = br.ReadString( );
                    names[group_index] = name;
                }
            }
            break;
            case (byte)'m':
            {
                Int32 group_count = br.ReadInt32( );

                SimpleMatch? current_match = null;
                {
                    Int64 native_start = br.ReadInt64( );
                    Int64 native_end = br.ReadInt64( );
                    checked
                    {
                        current_match = SimpleMatch.Create( index_converter.ConvertStartEnd( (int)native_start, (int)native_end ), stg );
                    }
                    current_match.AddDefaultGroup( );
                }

                for( int group_index = 1; group_index < group_count; ++group_index )
                {
                    Int64 native_start = br.ReadInt64( );
                    Int64 native_end = br.ReadInt64( );

                    bool success = native_start >= 0 && native_end >= 0;

                    string? name;
                    if( !names.TryGetValue( group_index, out name ) || name == null ) name = group_index.ToString( CultureInfo.InvariantCulture );

                    if( !success )
                    {
                        current_match.AddFailedGroup( name );
                    }
                    else
                    {
                        checked
                        {
                            current_match.AddSucceededGroup( index_converter.ConvertStartEnd( (int)native_start, (int)native_end ), name );
                        }
                    }
                }

                matches.Add( current_match );
            }
            break;
            case (byte)'e':
                done = true;
                break;
            default:
                throw new Exception( "Invalid response." );
            }
        }

        return new RegexMatches( matches.Count, matches );
    }

    private static string? AdjustErrorMessage( string error, string pattern )
    {
        // try to show character offset based on offset, which appears in error message

        Match m = RegexExtractNativeOffset( ).Match( error );

        if( m.Success && int.TryParse( m.Groups[1].Value, out int native_offset ) )
        {
            try
            {
                byte[] utf8_bytes = Encoding.UTF8.GetBytes( pattern );
                int char_offset = Encoding.UTF8.GetCharCount( utf8_bytes, 0, native_offset );

                if( char_offset != native_offset )
                {
                    string new_message = $"{error.TrimEnd( )}{Environment.NewLine}at character index {char_offset}";

                    return new_message;
                }
            }
            catch
            {
                if( Debugger.IsAttached ) Debugger.Break( );

                // ignore
            }
        }

        return error;
    }

    static string GetWorkerExePath( )
    {
        string assembly_location = Assembly.GetExecutingAssembly( ).Location;
        string assembly_dir = Path.GetDirectoryName( assembly_location )!;
        string worker_exe = Path.Combine( assembly_dir, @"PocketRegexWorker.bin" );

        return worker_exe;
    }

    private static FeatureMatrix BuildFeatureMatrix( bool PR_BYTES, bool PR_UCP )
    {
        return new FeatureMatrix
        {
            Parentheses = FeatureMatrix.PunctuationEnum.Normal,

            Brackets = true,
            ExtendedBrackets = false,

            VerticalLine = FeatureMatrix.PunctuationEnum.Normal,
            AlternationOnSeparateLines = false,

            InlineComments = true,
            XModeComments = true,
            InsideSets_XModeComments = false,

            Flags = true,
            ScopedFlags = true,
            CircumflexFlags = true,
            ScopedCircumflexFlags = true,
            XFlag = true,
            XXFlag = true,

            Literal_QE = true,
            InsideSets_Literal_QE = true,
            InsideSets_Literal_qBrace = false,

            Esc_a = true,
            Esc_b = false,
            Esc_e = true,
            Esc_f = true,
            Esc_n = true,
            Esc_r = true,
            Esc_t = true,
            Esc_v = false,
            Esc_Octal = FeatureMatrix.OctalEnum.Octal_2_3,
            Esc_Octal0_1_3 = false,
            Esc_oBrace = true,
            Esc_x2 = true,
            Esc_xBrace = true,
            Esc_u4 = false,
            Esc_U8 = false,
            Esc_uBrace = false,
            Esc_UBrace = false,
            Esc_c1 = true,
            Esc_C1 = false,
            Esc_CMinus = false,
            Esc_NBrace = true,
            GenericEscape = false,

            InsideSets_Esc_a = true,
            InsideSets_Esc_b = true,
            InsideSets_Esc_e = true,
            InsideSets_Esc_f = true,
            InsideSets_Esc_n = true,
            InsideSets_Esc_r = true,
            InsideSets_Esc_t = true,
            InsideSets_Esc_v = false,
            InsideSets_Esc_Octal = FeatureMatrix.OctalEnum.Octal_1_3,
            InsideSets_Esc_Octal0_1_3 = false,
            InsideSets_Esc_oBrace = true,
            InsideSets_Esc_x2 = true,
            InsideSets_Esc_xBrace = true,
            InsideSets_Esc_u4 = false,
            InsideSets_Esc_U8 = false,
            InsideSets_Esc_uBrace = false,
            InsideSets_Esc_UBrace = false,
            InsideSets_Esc_c1 = true,
            InsideSets_Esc_C1 = false,
            InsideSets_Esc_CMinus = false,
            InsideSets_Esc_NBrace = false,
            InsideSets_GenericEscape = false,

            Class_Dot = true,
            Class_Cbyte = false,
            Class_Ccp = false,
            Class_dD = true,
            Class_hHhexa = false,
            Class_hHhorspace = true,
            Class_lL = false,
            Class_N = true,
            Class_O = false,
            Class_R = true,
            Class_sS = true,
            Class_sSx = false,
            Class_uU = false,
            Class_vV = true,
            Class_wW = true,
            Class_X = false,
            Class_pP = true,
            Class_pPBrace = true,

            InsideSets_Class_dD = true,
            InsideSets_Class_hHhexa = false,
            InsideSets_Class_hHhorspace = true,
            InsideSets_Class_lL = false,
            InsideSets_Class_R = false,
            InsideSets_Class_sS = true,
            InsideSets_Class_sSx = false,
            InsideSets_Class_uU = false,
            InsideSets_Class_vV = true,
            InsideSets_Class_wW = true,
            InsideSets_Class_X = false,
            InsideSets_Class_pP = true,
            InsideSets_Class_pPBrace = true,
            InsideSets_Class_Name = true,
            InsideSets_Equivalence = false,
            InsideSets_Collating = false,

            InsideSets_Operators = false,
            InsideSets_OperatorsExtended = false,
            InsideSets_Operator_Ampersand = false,
            InsideSets_Operator_Plus = false,
            InsideSets_Operator_VerticalLine = false,
            InsideSets_Operator_Minus = false,
            InsideSets_Operator_MinusBased = false,
            InsideSets_Operator_Circumflex = false,
            InsideSets_Operator_Exclamation = false,
            InsideSets_Operator_DoubleAmpersand = false,
            InsideSets_Operator_DoubleVerticalLine = false,
            InsideSets_Operator_DoubleMinus = false,
            InsideSets_Operator_DoubleTilde = false,

            Anchor_Circumflex = true,
            Anchor_Dollar = true,
            Anchor_A = true,
            Anchor_Z = FeatureMatrix.AnchorZModeEnum.Correct,
            Anchor_z = true,
            Anchor_G = true,
            Anchor_G_Option = true,
            Anchor_bB = true,
            Anchor_bg = false,
            Anchor_bBBrace = false,
            Anchor_PosixWB = false,
            Anchor_K = true,
            Anchor_mM = false,
            Anchor_LtGt = false,
            Anchor_GraveApos = false,
            Anchor_yY = false,

            NamedGroup_Apos = true,
            NamedGroup_LtGt = true,
            NamedGroup_PLtGt = true,
            BalancingGroup = false,
            CapturingGroup = false,
            DuplicateGroupName = true,

            NoncapturingGroup = true,
            PositiveLookahead = true,
            NegativeLookahead = true,
            PositiveLookbehind = FeatureMatrix.LookModeEnum.AnyLength,
            NegativeLookbehind = FeatureMatrix.LookModeEnum.AnyLength,
            NestedLookaround = true,
            AtomicGroup = true,
            BranchReset = true,
            NonatomicPositiveLookahead = false,
            NonatomicPositiveLookbehind = false,
            AbsentOperator = false,
            AllowSpacesInGroups = false,
            CapturingLookaroundGroups = true,

            Backref_Num = FeatureMatrix.BackrefEnum.Any,
            Backref_kApos = true,
            Backref_kLtGt = true,
            Backref_kBrace = true,
            Backref_kNum = false,
            Backref_kNegNum = false,
            Backref_gApos = FeatureMatrix.BackrefModeEnum.Pattern,
            Backref_gLtGt = FeatureMatrix.BackrefModeEnum.Pattern,
            Backref_gNum = FeatureMatrix.BackrefModeEnum.Value,
            Backref_gNegNum = FeatureMatrix.BackrefModeEnum.Value,
            Backref_gBrace = FeatureMatrix.BackrefModeEnum.Value,
            Backref_PEqName = true,
            AllowSpacesInBackref = false,

            Recursive_Num = true,
            Recursive_PlusMinusNum = true,
            Recursive_R = true,
            Recursive_Name = true,
            Recursive_PGtName = true,
            Recursive_ReturnGroups = false,

            Quantifier_Asterisk = true,
            Quantifier_Plus = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Question = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces_FreeForm = FeatureMatrix.PunctuationEnum.None,
            Quantifier_Braces_Spaces = FeatureMatrix.SpaceUsageEnum.None,
            Quantifier_Braces_BadIsError = false,
            Quantifier_LowAbbrev = false,
            Quantifier_Lazy = true,
            Quantifier_Possessive = true,

            Conditional_BackrefByNumber = true,
            Conditional_BackrefByName = true,
            Conditional_Pattern = true,
            Conditional_PatternOrBackrefByName = false,
            Conditional_BackrefByName_Apos = true,
            Conditional_BackrefByName_LtGt = true,
            Conditional_R = true,
            Conditional_RName = true,
            Conditional_DEFINE = true,
            Conditional_VERSION = false,

            ControlVerbs = true,
            ScriptRuns = false,
            Callouts = false,

            EmptyConstruct = true,
            EmptyConstructX = false,
            EmptySet = false,
            EmptySetAny = false,

            Unicode_Class_Dot = !PR_BYTES,
            Unicode_Class_wW = !PR_BYTES && PR_UCP,
            InsideSets_Unicode = !PR_BYTES,
            UnicodeCaseFolding = !PR_BYTES,
            KeepSurrogatePairs = !PR_BYTES,
            FuzzyMatchingParams = false,
            TreatmentOfCatastrophicPatterns = FeatureMatrix.CatastrophicBacktrackingEnum.Accept,
            Σσς = !PR_BYTES,
            ßSS = false,
        };
    }

    [GeneratedRegex( @"^Error at offset (\d+):" )]
    private static partial Regex RegexExtractNativeOffset( );
}
