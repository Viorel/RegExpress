namespace JavaPlugin;

enum PackageEnum
{
    None,
    regex,
    re2j,
    safere,
    reggie,
    joni,
    regulator,
    corvus_ecma262,
}

enum KindEnum
{
    None,
    RE2,
    Rust,
    Java,
    TrinoJoni,
    TrinoLike,
}

enum ByteFrequenciesEnum
{
    None,
    uniform,
    englishText,
    json,
}

enum UnicodeVersionEnum
{
    None,
    DEFAULT,
    V13,
    V17,
    V18,
    LATEST
}

class Options
{
    public PackageEnum Package { get; set; } = PackageEnum.regex;

    public bool CANON_EQ { get; set; }
    public bool CASE_INSENSITIVE { get; set; }
    public bool COMMENTS { get; set; }
    public bool DOTALL { get; set; }
    public bool LITERAL { get; set; }
    public bool MULTILINE { get; set; }
    public bool UNICODE_CASE { get; set; }
    public bool UNICODE_CHARACTER_CLASS { get; set; }
    public bool UNIX_LINES { get; set; }
    public string? regionStart { get; set; } // (int)
    public string? regionEnd { get; set; } // (int)
    public bool useAnchoringBounds { get; set; } = true;
    public bool useTransparentBounds { get; set; } = false;

    // re2j

    public bool DISABLE_UNICODE_GROUPS { get; set; }
    public bool LONGEST_MATCH { get; set; } // joni too

    // joni

    public bool FIND_NOT_EMPTY { get; set; }
    public bool NEGATE_SINGLELINE { get; set; }
    public bool DONT_CAPTURE_GROUP { get; set; }
    public bool CAPTURE_GROUP { get; set; } = true;
    //
    public bool NOTBOL { get; set; }
    public bool NOTEOL { get; set; }
    public bool POSIX_REGION { get; set; }
    //
    public bool ASCII_RANGE { get; set; }
    public bool POSIX_BRACKET_ALL_RANGE { get; set; }
    public bool WORD_BOUND_ALL_RANGE { get; set; }
    //
    public bool NEWLINE_CRLF { get; set; }
    public bool NOTBOS { get; set; }
    public bool NOTEOS { get; set; }
    public bool CR_7_BIT { get; set; }

    public bool FindAll { get; set; } = true;

    // Reggie

    public bool CAPTURE_NAMED_ONLY { get; set; }
    public bool ALLOW_JDK_FALLBACK { get; set; }

    // Regulator

    public KindEnum Kind { get; set; } = KindEnum.Java;
    public ByteFrequenciesEnum ByteFrequencies { get; set; } = ByteFrequenciesEnum.None;

    public bool AnyByteEscape { get; set; }
    public bool EmptyMatchAfterMatch { get; set; }
    public bool NeverNewline { get; set; }
    public bool OneLine { get; set; } //
    public bool PerlClasses { get; set; }
    public bool PosixSyntax { get; set; }
    public bool Utf8EmptyMatchBoundaries { get; set; }
    public bool WordBoundary { get; set; }
    public bool Octal { get; set; }
    public bool Bytes { get; set; }
    public bool SwapGreed { get; set; }
    public string? MaxMemory { get; set; }
    public string? NestLimit { get; set; }
    public string? Escape { get; set; }

    // Corvus

    public UnicodeVersionEnum UnicodeVersion { get; set; } = UnicodeVersionEnum.DEFAULT;
    public bool d { get; set; }
    public bool g { get; set; }
    public bool y { get; set; }
    public string? timeout { get; set; }

    public Options Clone( )
    {
        return (Options)MemberwiseClone( );
    }
}
