using System.Windows.Automation;

namespace ZigPlugin;

enum RegexLibraryEnum
{
    None,
    ZigDashRegex,
    Mvzr,
    Pzre,
    EziGex,
    Zoptia0regex,
    ZDashRegex, // "z-regex"
    ZRegex,
    RegexDotZig, // "regex.zig"
    Spectra,
    StdxRegex,
    RegexDashZig, // "regex-zig"
}

enum CaseFoldEnum
{
    Unknown,
    none,
    simple,
    full,
}

enum ByteEngineEnum
{
    None,
    auto,
    enabled,
    disabled,
}

enum SimdModeEnum
{
    None,
    auto,
    off,
}

enum DialectEnum
{
    None,
    rust,
    ecmascript,
}

enum AnchorEnum
{
    None,
    no,
    start,
    both,
}

enum MatchingEnum
{
    None,
    leftmost_first,
    leftmost_longest,
}

enum RegexDashZigDialectEnum
{
    None,
    oniguruma,
    pcre,
    perl,
    posix_bre,
    posix_ere,
    rust,
}

enum RegexDashZigEngineEnum
{
    None,
    auto,
    backtrack,
    pike,
    dfa,
}

enum RegexDashZigEnum
{
    Unknown,
    none,
    word,
    line
}


class Options
{
    public RegexLibraryEnum Library { get; set; } = RegexLibraryEnum.ZigDashRegex;

    public bool case_insensitive { get; set; }
    public bool multiline { get; set; }
    public bool dot_all { get; set; }
    public bool extended { get; set; }
    public bool unicode { get; set; } = true;
    public bool unicode_sets { get; set; }
    public bool ecmascript { get; set; }
    //public bool bytes { get; set; } // not supported here

    public CaseFoldEnum case_fold { get; set; } = CaseFoldEnum.Unknown;
    public string? max_repetition { get; set; }
    public ByteEngineEnum byte_engine { get; set; } = ByteEngineEnum.None;
    public bool unicode_word_boundary_in_dfa { get; set; }
    public bool prefilter { get; set; }
    public SimdModeEnum simd { get; set; } = SimdModeEnum.None;

    public bool posix { get; set; }
    public bool longest { get; set; }
    public bool literal { get; set; }

    public bool sticky { get; set; }
    public bool v { get; set; } = true;
    public bool possessive { get; set; }

    public bool ungreedy { get; set; }
    public bool ascii { get; set; }

    public string? maxPatternLength { get; set; }
    public string? maxNestingDepth { get; set; }
    public string? maxProgramSize { get; set; }
    public string? maxCaptures { get; set; }
    public string? maxRepetition { get; set; }
    public string? startOffset { get; set; }

    public DialectEnum Dialect { get; set; } = DialectEnum.rust;
    public AnchorEnum Anchor { get; set; } = AnchorEnum.no;
    public MatchingEnum Matching { get; set; } = MatchingEnum.leftmost_first;
    public bool utf8 { get; set; } = true;
    public bool overlapping { get; set; }

    public string? storageSize { get; set; } = "1000";

    public RegexDashZigDialectEnum RegexDashZigDialect { get; set; } = RegexDashZigDialectEnum.perl;
    public RegexDashZigEngineEnum RegexDashZigEngine { get; set; } = RegexDashZigEngineEnum.auto;
    public RegexDashZigEnum RegexDashZigWhole { get; set; } = RegexDashZigEnum.none;
    public string? max_pattern_len { get; set; }
    public string? max_depth { get; set; }
    public string? max_repeat { get; set; }
    public string? max_program_len { get; set; }
    public string? max_capture_bytes { get; set; }
    public string? max_steps { get; set; }
    public string? max_stack { get; set; }
    public string? max_dfa_cache { get; set; }
    public bool dollar_endonly { get; set; }

    public Options Clone( )
    {
        return (Options)MemberwiseClone( );
    }
}
