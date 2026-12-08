namespace RegExpressLibrary;

// "engines.json" file

public sealed class EnginesData
{
    public required EngineData[] engines { get; set; }
}

public sealed class EngineData
{
    public required string path { get; set; }
    public bool no_fm { get; set; } // do not include this plugin to "Feature Matrix" exports
}
