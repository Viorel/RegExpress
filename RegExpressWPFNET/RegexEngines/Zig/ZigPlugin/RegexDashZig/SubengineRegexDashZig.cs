using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows.Media;


namespace ZigPlugin.RegexDashZig;

class SubengineRegexDashZig( Options options ) : RegexSubengine
{
    static readonly LazyData<(RegexDashZigDialectEnum dialect, bool utf8, bool unicode), FeatureMatrix> LazyFeatureMatrix = new( d => BuildFeatureMatrix( d.dialect, d.utf8, d.unicode ) );

    public override RegexEngineCapabilityEnum GetCapabilities( )
    {
        return RegexEngineCapabilityEnum.None;
    }

    public override SyntaxOptions GetSyntaxOptions( )
    {
        FeatureMatrix fm = LazyFeatureMatrix.GetValue( (options.RegexDashZigDialect, options.utf8, options.unicode) );

        return new SyntaxOptions
        {
            XLevel = fm.XModeComments && options.extended ? XLevelEnum.x : XLevelEnum.none,
            FeatureMatrix = fm,
        };
    }

    public override RegexMatches GetMatches( ICancellable cnc, string pattern, string text )
    {
        Debug.Assert( options.Library == RegexLibraryEnum.RegexDashZig );

        var json_object = new
        {
            pattern = pattern,
            text = text,
            options = new
            {
                ignore_case = options.case_insensitive,
                utf8 = options.utf8,
                unicode = options.unicode,
                multi_line = options.multiline,
                dot_all = options.dot_all,
                extended = options.extended,

                dialect = Enum.GetName( options.RegexDashZigDialect ),
                engine = Enum.GetName( options.RegexDashZigEngine ),

                limits = new
                {
                    max_pattern_len = ValidationUtilities.ParseUInt64( "max_pattern_len", options.max_pattern_len ),
                    max_depth = ValidationUtilities.ParseUInt32( "max_depth", options.max_depth ),
                    max_repeat = ValidationUtilities.ParseUInt32( "max_repeat", options.max_repeat ),
                    max_program_len = ValidationUtilities.ParseUInt64( "max_program_len", options.max_program_len ),
                    max_capture_bytes = ValidationUtilities.ParseUInt64( "max_capture_bytes", options.max_capture_bytes ),
                    max_steps = ValidationUtilities.ParseUInt64( "max_steps", options.max_steps ),
                    max_stack = ValidationUtilities.ParseUInt64( "max_stack", options.max_stack ),
                    max_dfa_cache = ValidationUtilities.ParseUInt64( "max_dfa_cache", options.max_dfa_cache ),
                },

                pcre_options = new
                {
                    dollar_endonly = options.dollar_endonly,
                    ascii_digits = options.ascii,
                    whole = Enum.GetName( options.RegexDashZigWhole ),
                },
            },
        };

        string json = JsonSerializer.Serialize( json_object );

        using ProcessHelper ph = new( GetWorkerExePath( ) );

        ph.AllEncoding = EncodingEnum.UTF8;

        ph.StreamWriter = sw =>
        {
            sw.Write( json );
        };

        if( !ph.Start( cnc ) ) return RegexMatches.Empty;

        if( !string.IsNullOrWhiteSpace( ph.Error ) ) throw new Exception( ph.Error );

#if DEBUG
        using StreamReader sr = new( ph.OutputStream );
        string output = sr.ReadToEnd( );
        Rootobject? root_object = JsonSerializer.Deserialize<Rootobject>( output );
#else
        Rootobject? root_object = JsonSerializer.Deserialize<Rootobject>( ph.OutputStream );
#endif

        if( root_object == null ) throw new Exception( "Null response" );

        return CommonUtilities.ProcessResponse( cnc, text, root_object, IndexConverter.IndexKindEnum.Utf8, IndexConverter.RangeKindEnum.StartEnd );
    }

    static string GetWorkerExePath( )
    {
        string assembly_location = Assembly.GetExecutingAssembly( ).Location;
        string assembly_dir = Path.GetDirectoryName( assembly_location )!;
        string worker_exe = Path.Combine( assembly_dir, @"Regex_ZigWorker.bin" );

        return worker_exe;
    }

    private static FeatureMatrix BuildFeatureMatrix( RegexDashZigDialectEnum dialect, bool utf8, bool unicode )
    {
        bool oniguruma = dialect == RegexDashZigDialectEnum.oniguruma;
        bool posix_bre = dialect == RegexDashZigDialectEnum.posix_bre;
        bool posix_ere = dialect == RegexDashZigDialectEnum.posix_ere;
        bool posix = posix_bre || posix_ere;
        bool pcre = dialect == RegexDashZigDialectEnum.pcre;
        bool perl = dialect == RegexDashZigDialectEnum.perl;
        bool rust = dialect == RegexDashZigDialectEnum.rust;

        bool grand3 = oniguruma || pcre || perl;
        bool grand4 = oniguruma || pcre || rust || perl;

        return new FeatureMatrix
        {
            Parentheses = posix_bre ? FeatureMatrix.PunctuationEnum.Backslashed : FeatureMatrix.PunctuationEnum.Normal,

            Brackets = true,
            ExtendedBrackets = false,

            VerticalLine = posix_bre ? FeatureMatrix.PunctuationEnum.Backslashed : FeatureMatrix.PunctuationEnum.Normal,
            AlternationOnSeparateLines = false,

            InlineComments = grand3,
            XModeComments = grand4,
            InsideSets_XModeComments = false,

            Flags = grand4,
            ScopedFlags = grand4,
            CircumflexFlags = pcre,
            ScopedCircumflexFlags = pcre,
            XFlag = grand4,
            XXFlag = pcre,

            Literal_QE = grand3,
            InsideSets_Literal_QE = pcre,
            InsideSets_Literal_qBrace = false,

            Esc_a = grand4,
            Esc_b = false,
            Esc_e = grand4,
            Esc_f = grand4,
            Esc_n = grand4,
            Esc_r = grand4,
            Esc_t = grand4,
            Esc_v = oniguruma || rust || perl,
            Esc_Octal = grand3 ? FeatureMatrix.OctalEnum.Octal_2_3 : FeatureMatrix.OctalEnum.None,
            Esc_Octal0_1_3 = false,
            Esc_oBrace = pcre,
            Esc_x2 = grand4,
            Esc_xBrace = grand4,
            Esc_u4 = rust,
            Esc_U8 = rust,
            Esc_uBrace = rust,
            Esc_UBrace = rust,
            Esc_c1 = pcre,
            Esc_C1 = false,
            Esc_CMinus = false,
            Esc_NBrace = pcre,
            GenericEscape = posix,

            InsideSets_Esc_a = grand4,
            InsideSets_Esc_b = grand3,
            InsideSets_Esc_e = grand4,
            InsideSets_Esc_f = grand4,
            InsideSets_Esc_n = grand4,
            InsideSets_Esc_r = grand4,
            InsideSets_Esc_t = grand4,
            InsideSets_Esc_v = oniguruma || rust || perl,
            InsideSets_Esc_Octal = pcre ? FeatureMatrix.OctalEnum.Octal_1_3 : FeatureMatrix.OctalEnum.None,
            InsideSets_Esc_Octal0_1_3 = false,
            InsideSets_Esc_oBrace = pcre,
            InsideSets_Esc_x2 = grand4,
            InsideSets_Esc_xBrace = grand4,
            InsideSets_Esc_u4 = rust,
            InsideSets_Esc_U8 = rust,
            InsideSets_Esc_uBrace = rust,
            InsideSets_Esc_UBrace = rust,
            InsideSets_Esc_c1 = pcre,
            InsideSets_Esc_C1 = false,
            InsideSets_Esc_CMinus = false,
            InsideSets_Esc_NBrace = pcre,
            InsideSets_GenericEscape = false,

            Class_Dot = true,
            Class_Cbyte = pcre,
            Class_Ccp = false,
            Class_dD = grand4,
            Class_hHhexa = oniguruma,
            Class_hHhorspace = pcre || perl,
            Class_lL = false,
            Class_N = pcre,
            Class_O = false,
            Class_R = pcre,
            Class_sS = true,
            Class_sSx = false,
            Class_uU = false,
            Class_vV = pcre,
            Class_wW = true,
            Class_X = pcre,
            Class_pP = grand4,
            Class_pPBrace = grand4,

            InsideSets_Class_dD = grand4,
            InsideSets_Class_hHhexa = oniguruma,
            InsideSets_Class_hHhorspace = pcre || perl,
            InsideSets_Class_lL = false,
            InsideSets_Class_R = false,
            InsideSets_Class_sS = grand4,
            InsideSets_Class_sSx = false,
            InsideSets_Class_uU = false,
            InsideSets_Class_vV = pcre,
            InsideSets_Class_wW = grand4,
            InsideSets_Class_X = false,
            InsideSets_Class_pP = grand4,
            InsideSets_Class_pPBrace = grand4,
            InsideSets_Class_Name = true,
            InsideSets_Equivalence = false,
            InsideSets_Collating = false,

            InsideSets_Operators = rust,
            InsideSets_OperatorsExtended = false,
            InsideSets_Operator_Ampersand = false,
            InsideSets_Operator_Plus = false,
            InsideSets_Operator_VerticalLine = false,
            InsideSets_Operator_Minus = false,
            InsideSets_Operator_MinusBased = false,
            InsideSets_Operator_Circumflex = false,
            InsideSets_Operator_Exclamation = false,
            InsideSets_Operator_DoubleAmpersand = rust,
            InsideSets_Operator_DoubleVerticalLine = false,
            InsideSets_Operator_DoubleMinus = rust,
            InsideSets_Operator_DoubleTilde = rust,

            Anchor_Circumflex = true,
            Anchor_Dollar = true,
            Anchor_A = grand4,
            Anchor_Z = grand3 ? FeatureMatrix.AnchorZModeEnum.Correct : FeatureMatrix.AnchorZModeEnum.None,
            Anchor_z = grand4,
            Anchor_G = grand3,
            Anchor_G_Option = grand3,
            Anchor_bB = true,
            Anchor_bg = false,
            Anchor_bBBrace = rust,
            Anchor_PosixWB = pcre || perl,
            Anchor_K = pcre,
            Anchor_mM = false,
            Anchor_LtGt = posix || rust,
            Anchor_GraveApos = posix,
            Anchor_yY = false,

            NamedGroup_Apos = grand3,
            NamedGroup_LtGt = grand4,
            NamedGroup_PLtGt = grand4,
            BalancingGroup = false,
            CapturingGroup = false,
            DuplicateGroupName = oniguruma || perl,

            NoncapturingGroup = grand4,
            PositiveLookahead = grand3,
            NegativeLookahead = grand3,
            PositiveLookbehind = oniguruma || perl ? FeatureMatrix.LookModeEnum.FixedLength : pcre ? FeatureMatrix.LookModeEnum.BoundedLength : FeatureMatrix.LookModeEnum.None,
            NegativeLookbehind = oniguruma || perl ? FeatureMatrix.LookModeEnum.FixedLength : pcre ? FeatureMatrix.LookModeEnum.BoundedLength : FeatureMatrix.LookModeEnum.None,
            NestedLookaround = grand3,
            AtomicGroup = grand3,
            BranchReset = pcre,
            NonatomicPositiveLookahead = pcre,
            NonatomicPositiveLookbehind = pcre,
            AbsentOperator = false,
            AllowSpacesInGroups = false,
            CapturingLookaroundGroups = pcre,

            Backref_Num = oniguruma || pcre || perl ? FeatureMatrix.BackrefEnum.Any : posix ? FeatureMatrix.BackrefEnum.OneDigit : FeatureMatrix.BackrefEnum.None,
            Backref_kApos = grand3,
            Backref_kLtGt = grand3,
            Backref_kBrace = pcre,
            Backref_kNum = false,
            Backref_kNegNum = false,
            Backref_gApos = pcre ? FeatureMatrix.BackrefModeEnum.Pattern : FeatureMatrix.BackrefModeEnum.None,
            Backref_gLtGt = pcre ? FeatureMatrix.BackrefModeEnum.Pattern : FeatureMatrix.BackrefModeEnum.None,
            Backref_gNum = pcre ? FeatureMatrix.BackrefModeEnum.Value : FeatureMatrix.BackrefModeEnum.None,
            Backref_gNegNum = pcre ? FeatureMatrix.BackrefModeEnum.Value : FeatureMatrix.BackrefModeEnum.None,
            Backref_gBrace = pcre ? FeatureMatrix.BackrefModeEnum.Value : FeatureMatrix.BackrefModeEnum.None,
            Backref_PEqName = pcre,
            AllowSpacesInBackref = false,

            Recursive_Num = pcre,
            Recursive_PlusMinusNum = pcre,
            Recursive_R = pcre,
            Recursive_Name = pcre,
            Recursive_PGtName = pcre,
            Recursive_ReturnGroups = false,

            Quantifier_Asterisk = true,
            Quantifier_Plus = posix_bre ? FeatureMatrix.PunctuationEnum.Backslashed : FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Question = posix_bre ? FeatureMatrix.PunctuationEnum.Backslashed : FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces = posix_bre ? FeatureMatrix.PunctuationEnum.Backslashed : FeatureMatrix.PunctuationEnum.Normal,
            Quantifier_Braces_FreeForm = FeatureMatrix.PunctuationEnum.None,
            Quantifier_Braces_Spaces = FeatureMatrix.SpaceUsageEnum.None,
            Quantifier_Braces_BadIsError = posix_bre || rust,
            Quantifier_LowAbbrev = oniguruma || posix || pcre || perl,
            Quantifier_Lazy = grand4,
            Quantifier_Possessive = oniguruma || pcre || perl,

            Conditional_BackrefByNumber = pcre,
            Conditional_BackrefByName = pcre,
            Conditional_Pattern = pcre,
            Conditional_PatternOrBackrefByName = false,
            Conditional_BackrefByName_Apos = pcre,
            Conditional_BackrefByName_LtGt = pcre,
            Conditional_R = pcre,
            Conditional_RName = pcre,
            Conditional_DEFINE = pcre,
            Conditional_VERSION = pcre,

            ControlVerbs = pcre,
            ScriptRuns = pcre,
            Callouts = false,

            EmptyConstruct = grand4,
            EmptyConstructX = false,
            EmptySet = false,
            EmptySetAny = false,

            Unicode_Class_Dot = true,
            Unicode_Class_wW = unicode,
            InsideSets_Unicode = true,
            UnicodeCaseFolding = true,
            KeepSurrogatePairs = true,
            FuzzyMatchingParams = false,
            TreatmentOfCatastrophicPatterns = FeatureMatrix.CatastrophicBacktrackingEnum.Accept,
            Σσς = true,
            ßSS = false,

            Ext_Ph2 = true,
        };
    }
}
