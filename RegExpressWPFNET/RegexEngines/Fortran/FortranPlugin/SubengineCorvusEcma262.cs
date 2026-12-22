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


namespace FortranPlugin;

partial class SubengineCorvusEcma262( Options options ) : RegexSubengine
{
    static readonly LazyData<(bool Unicode, bool UnicodeSets), FeatureMatrix> LazyFeatureMatrix = new( d => BuildFeatureMatrix( d.Unicode, d.UnicodeSets ) );

    public override RegexEngineCapabilityEnum GetCapabilities( )
    {
        return RegexEngineCapabilityEnum.None;
    }

    public override SyntaxOptions GetSyntaxOptions( )
    {
        FeatureMatrix fm = LazyFeatureMatrix.GetValue( (options.u, options.v) );

        return new SyntaxOptions
        {
            XLevel = XLevelEnum.none,
            FeatureMatrix = fm,
        };
    }

    public override RegexMatches GetMatches( ICancellable cnc, string pattern, string text )
    {
        Debug.Assert( options.Module == ModuleEnum.CorvusEcma262 );

        string adjusted_pattern = pattern.Replace( "\x1B", " " ).Replace( "\r", "\x1Br" ).Replace( "\n", "\x1Bn" );
        string adjusted_text = text.Replace( "\x1B", " " ).Replace( "\r", "\x1Br" ).Replace( "\n", "\x1Bn" );

        string flags = "";
        if( options.d ) flags += "d";
        if( options.MatchAll ) flags += "g";
        if( options.ignorecase ) flags += "i";
        if( options.multiline ) flags += "m";
        if( options.dotall ) flags += "s";
        if( options.u ) flags += "u";
        if( options.v ) flags += "v";
        if( options.y ) flags += "y";

        using ProcessHelper ph = new( GetWorkerExePath( ) );

        ph.AllEncoding = EncodingEnum.UTF8;

        ph.StreamWriter = sw =>
        {
            sw.WriteLine( adjusted_pattern );
            sw.WriteLine( adjusted_text );
            sw.WriteLine( flags );
        };

        if( !ph.Start( cnc ) ) return RegexMatches.Empty;

        if( !string.IsNullOrWhiteSpace( ph.Error ) ) throw new Exception( AdjustErrorMessage( ph.Error, pattern, options.u || options.v ) );

        List<SimpleMatch> matches = [];
        SimpleTextGetter text_getter = new( text );
        Utf8IndexConverter index_converter = new( text );
        Dictionary<int, string> names = [];
        string? line;

        while( ( line = ph.StreamReader.ReadLine( ) ) != null )
        {
            if( cnc.IsCancellationRequested ) break;

            line = line.Trim( );

            if( line.Length == 0 ) continue;
            if( line.StartsWith( "d " ) ) continue; // (for debugging)

            {
                // name

                Match m = ParseNameRegex( ).Match( line );
                if( m.Success )
                {
                    int group_index = int.Parse( m.Groups[1].Value, CultureInfo.InvariantCulture );
                    string name = m.Groups[2].Value;
                    names[group_index] = name;

                    continue;
                }
            }

            {
                // match

                Match m = ParseMatchRegex( ).Match( line );
                if( m.Success )
                {
                    int native_start = int.Parse( m.Groups[1].Value, CultureInfo.InvariantCulture ); // (1..), UTF-8
                    int native_end = int.Parse( m.Groups[2].Value, CultureInfo.InvariantCulture ); // (inclusive, 1..)
                    if( native_end < native_start ) native_end = native_start - 1; // empty match

                    --native_start; // (but keep 'native_end')

                    SimpleMatch match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), text_getter );
                    match.AddDefaultGroup( );

                    matches.Add( match );

                    continue;
                }
            }

            {
                // group

                Match m = ParseGroupRegex( ).Match( line );
                if( m.Success )
                {
                    int native_start = int.Parse( m.Groups[1].Value, CultureInfo.InvariantCulture ); // (1..), UTF-8
                    int native_end = int.Parse( m.Groups[2].Value, CultureInfo.InvariantCulture ); // (inclusive, 1..)

                    bool success = native_start > 0 && native_end >= 0;

                    SimpleMatch match = matches.Last( );
                    int group_index = match.Groups.Count( );

                    // Abandoned, because names do not always correspond to groups
                    //string? name = null;
                    //if( names.TryGetValue( group_index, out string? name0 ) ) name = name0;
                    //name ??= group_index.ToString( CultureInfo.InvariantCulture );
                    string name = group_index.ToString( CultureInfo.InvariantCulture );

                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        if( native_end < native_start ) native_end = native_start - 1; // empty group

                        --native_start; // (but keep 'native_end')

                        match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                    }

                    continue;
                }
            }

#if DEBUG
            if( !string.IsNullOrWhiteSpace( line ) )
            {
                // invalid line
                if( Debugger.IsAttached ) Debugger.Break( );
            }
#endif
        }

        return new RegexMatches( matches.Count, matches );
    }


    private static string? AdjustErrorMessage( string error, string pattern, bool isUorV )
    {
        // try to show character offset based on offset, which appears in error message

        Match m = RegexExtractNativeOffset( ).Match( error );

        if( m.Success && int.TryParse( m.Groups[1].Value, out int native_offset ) )
        {
            try
            {
                int char_offset;
                if( isUorV )
                {
                    SurrogatePairsHelper sph = new( pattern );
                    char_offset = sph.ToCharIndex( native_offset );
                }
                else
                {
                    char_offset = native_offset;
                }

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
        string worker_exe = Path.Combine( assembly_dir, @"CorvusEcma262Worker.bin" );

        return worker_exe;
    }

    static FeatureMatrix BuildFeatureMatrix( bool u, bool v )
    {
        return new FeatureMatrix
        {
            Parentheses = FeatureMatrix.PunctuationEnum.Normal,

            Brackets = true,
            ExtendedBrackets = false,

            VerticalLine = FeatureMatrix.PunctuationEnum.Normal,
            AlternationOnSeparateLines = false,

            InlineComments = false,
            XModeComments = false,
            InsideSets_XModeComments = false,

            Flags = false,
            ScopedFlags = true,
            CircumflexFlags = false,
            ScopedCircumflexFlags = false,
            XFlag = false,
            XXFlag = false,

            Literal_QE = false,
            InsideSets_Literal_QE = false,
            InsideSets_Literal_qBrace = v,

            Esc_a = false,
            Esc_b = false,
            Esc_e = false,
            Esc_f = true,
            Esc_n = true,
            Esc_r = true,
            Esc_t = true,
            Esc_v = true,
            Esc_Octal = ( u || v ) ? FeatureMatrix.OctalEnum.None : FeatureMatrix.OctalEnum.Octal_1_3,
            Esc_Octal0_1_3 = false,
            Esc_oBrace = false,
            Esc_x2 = true,
            Esc_xBrace = false,
            Esc_u4 = true,
            Esc_U8 = false,
            Esc_uBrace = u || v,
            Esc_UBrace = false,
            Esc_c1 = true,
            Esc_C1 = false,
            Esc_CMinus = false,
            Esc_NBrace = false,
            GenericEscape = !( u || v ),

            InsideSets_Esc_a = false,
            InsideSets_Esc_b = true,
            InsideSets_Esc_e = false,
            InsideSets_Esc_f = true,
            InsideSets_Esc_n = true,
            InsideSets_Esc_r = true,
            InsideSets_Esc_t = true,
            InsideSets_Esc_v = true,
            InsideSets_Esc_Octal = ( u || v ) ? FeatureMatrix.OctalEnum.None : FeatureMatrix.OctalEnum.Octal_1_3,
            InsideSets_Esc_Octal0_1_3 = false,
            InsideSets_Esc_oBrace = false,
            InsideSets_Esc_x2 = true,
            InsideSets_Esc_xBrace = false,
            InsideSets_Esc_u4 = true,
            InsideSets_Esc_U8 = false,
            InsideSets_Esc_uBrace = u || v,
            InsideSets_Esc_UBrace = false,
            InsideSets_Esc_c1 = true,
            InsideSets_Esc_C1 = false,
            InsideSets_Esc_CMinus = false,
            InsideSets_Esc_NBrace = false,
            InsideSets_GenericEscape = !( u || v ),

            Class_Dot = true,
            Class_Cbyte = false,
            Class_Ccp = false,
            Class_dD = true,
            Class_hHhexa = false,
            Class_hHhorspace = false,
            Class_lL = false,
            Class_N = false,
            Class_O = false,
            Class_R = false,
            Class_sS = true,
            Class_sSx = false,
            Class_uU = false,
            Class_vV = false,
            Class_wW = true,
            Class_X = false,
            Class_pP = false,
            Class_pPBrace = u || v,

            InsideSets_Class_dD = true,
            InsideSets_Class_hHhexa = false,
            InsideSets_Class_hHhorspace = false,
            InsideSets_Class_lL = false,
            InsideSets_Class_R = false,
            InsideSets_Class_sS = true,
            InsideSets_Class_sSx = false,
            InsideSets_Class_uU = false,
            InsideSets_Class_vV = false,
            InsideSets_Class_wW = true,
            InsideSets_Class_X = false,
            InsideSets_Class_pP = false,
            InsideSets_Class_pPBrace = u || v,
            InsideSets_Class_Name = false,
            InsideSets_Equivalence = false,
            InsideSets_Collating = false,

            InsideSets_Operators = v,
            InsideSets_OperatorsExtended = false,
            InsideSets_Operator_Ampersand = false,
            InsideSets_Operator_Plus = false,
            InsideSets_Operator_VerticalLine = false,
            InsideSets_Operator_Minus = false,
            InsideSets_Operator_MinusBased = false,
            InsideSets_Operator_Circumflex = false,
            InsideSets_Operator_Exclamation = false,
            InsideSets_Operator_DoubleAmpersand = v,
            InsideSets_Operator_DoubleVerticalLine = false,
            InsideSets_Operator_DoubleMinus = v,
            InsideSets_Operator_DoubleTilde = false,

            Anchor_Circumflex = true,
            Anchor_Dollar = true,
            Anchor_A = false,
            Anchor_Z = FeatureMatrix.AnchorZModeEnum.None,
            Anchor_z = false,
            Anchor_G = false,
            Anchor_G_Option = true,
            Anchor_bB = true,
            Anchor_bg = false,
            Anchor_bBBrace = false,
            Anchor_PosixWB = false,
            Anchor_K = false,
            Anchor_mM = false,
            Anchor_LtGt = false,
            Anchor_GraveApos = false,
            Anchor_yY = false,

            NamedGroup_Apos = false,
            NamedGroup_LtGt = true,
            NamedGroup_PLtGt = false,
            BalancingGroup = false,
            CapturingGroup = false,
            DuplicateGroupName = true,

            NoncapturingGroup = true,
            PositiveLookahead = true,
            NegativeLookahead = true,
            PositiveLookbehind = FeatureMatrix.LookModeEnum.AnyLength,
            NegativeLookbehind = FeatureMatrix.LookModeEnum.AnyLength,
            NestedLookaround = true,
            AtomicGroup = false,
            BranchReset = false,
            NonatomicPositiveLookahead = false,
            NonatomicPositiveLookbehind = false,
            AbsentOperator = false,
            AllowSpacesInGroups = false,
            CapturingLookaroundGroups = true,

            Backref_Num = FeatureMatrix.BackrefEnum.Any,
            Backref_kApos = false,
            Backref_kLtGt = true,
            Backref_kBrace = false,
            Backref_kNum = false,
            Backref_kNegNum = false,
            Backref_gApos = FeatureMatrix.BackrefModeEnum.None,
            Backref_gLtGt = FeatureMatrix.BackrefModeEnum.None,
            Backref_gNum = FeatureMatrix.BackrefModeEnum.None,
            Backref_gNegNum = FeatureMatrix.BackrefModeEnum.None,
            Backref_gBrace = FeatureMatrix.BackrefModeEnum.None,
            Backref_PEqName = false,
            AllowSpacesInBackref = false,

            Recursive_Num = false,
            Recursive_PlusMinusNum = false,
            Recursive_R = false,
            Recursive_Name = false,
            Recursive_PGtName = false,
            Recursive_ReturnGroups = false,

            Quantifier_Asterisk = true,
            Quantifier_Plus = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Question = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces = FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces_FreeForm = FeatureMatrix.PunctuationEnum.None,
            Quantifier_Braces_Spaces = FeatureMatrix.SpaceUsageEnum.None,
            Quantifier_Braces_BadIsError = u || v,
            Quantifier_LowAbbrev = false,
            Quantifier_Lazy = true,
            Quantifier_Possessive = false,

            Conditional_BackrefByNumber = false,
            Conditional_BackrefByName = false,
            Conditional_Pattern = false,
            Conditional_PatternOrBackrefByName = false,
            Conditional_BackrefByName_Apos = false,
            Conditional_BackrefByName_LtGt = false,
            Conditional_R = false,
            Conditional_RName = false,
            Conditional_DEFINE = false,
            Conditional_VERSION = false,

            ControlVerbs = false,
            ScriptRuns = false,
            Callouts = false,

            EmptyConstruct = false,
            EmptyConstructX = false,
            EmptySet = true,
            EmptySetAny = true,

            Unicode_Class_Dot = true,
            Unicode_Class_wW = false,
            InsideSets_Unicode = true,
            UnicodeCaseFolding = true,
            KeepSurrogatePairs = u || v,
            FuzzyMatchingParams = false,
            TreatmentOfCatastrophicPatterns = FeatureMatrix.CatastrophicBacktrackingEnum.Accept,
            Σσς = true,
            ßSS = false,

            Ext_Ph1 = true,
            Ext_Ph2 = true,
            Ext_Ph3 = true,
        };
    }

    [GeneratedRegex( @" ecmaregex: .+? at offset (\d+) in " )]
    private static partial Regex RegexExtractNativeOffset( );

    [GeneratedRegex( @"(?x)^\s* n \s+ (\d+) \s+ (\w+)" )]
    private static partial Regex ParseNameRegex( );

    [GeneratedRegex( @"(?x)^\s* m \s+ (\d+) \s+ (\d+)" )]
    private static partial Regex ParseMatchRegex( );

    [GeneratedRegex( @"(?x)^\s* g \s+ (-?\d+) \s+ (-?\d+)" )]
    private static partial Regex ParseGroupRegex( );
}
