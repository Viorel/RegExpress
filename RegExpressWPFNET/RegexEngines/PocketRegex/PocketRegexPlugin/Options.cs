namespace PocketRegexPlugin;

sealed class Options
{

    // Compiling

    public bool PR_CASELESS { get; set; }
    public bool PR_MULTILINE { get; set; }
    public bool PR_DOTALL { get; set; }
    public bool PR_EXTENDED { get; set; }
    public bool PR_EXTENDED_MORE { get; set; }
    public bool PR_NO_CAPTURE { get; set; }
    public bool PR_UNGREEDY { get; set; }
    public bool PR_DUPNAMES { get; set; }
    public bool PR_UCP { get; set; }
    public bool PR_BYTES { get; set; }
    public bool PR_ANCHORED { get; set; }
    public bool PR_DOLLAR_END { get; set; }
    public bool PR_LITERAL { get; set; }

    // Matching

    public bool use_matching_flags { get; set; }
    public bool PR_AT_START { get; set; }
    public bool PR_NOT_EMPTY { get; set; }
    public bool PR_NOT_EMPTY_AT_START { get; set; }
    public bool PR_NOT_BOL { get; set; }
    public bool PR_NOT_EOL { get; set; }

    public string? PR_MAX_NESTING { get; set; } = null;
    public string? PR_STEP_LIMIT { get; set; } = null;


    public Options Clone( )
    {
        return (Options)MemberwiseClone( );
    }
}
