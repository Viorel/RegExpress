namespace FortranPlugin;

enum ModuleEnum
{
    None,
    Forgex,
    RegexPerazz,
    RegexJeyemhex,
    Fregex,
    CorvusEcma262,
}

class Options
{
    public ModuleEnum Module { get; set; } = ModuleEnum.Forgex;

    public bool ignorecase { get; set; }
    public bool multiline { get; set; }
    public bool dotall { get; set; }
    public string? step_limit { get; set; } = null;

    public bool d { get; set; } = true;
    public bool u { get; set; }
    public bool v { get; set; } = true;
    public bool y { get; set; }

    public bool MatchAll { get; set; } = true;

    public Options Clone( )
    {
        return (Options)MemberwiseClone( );
    }
}
