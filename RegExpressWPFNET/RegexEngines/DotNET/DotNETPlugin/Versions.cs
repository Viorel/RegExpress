using DotNETPlugin.DotNet10;
using DotNETPlugin.DotNet11;
using DotNETPlugin.DotNetFramework;
using RegExpressLibrary;
using System;


namespace DotNETPlugin;

static class Versions
{
    static readonly Lazy<string?> LazyVersionDotNet10 = new( DotNETPlugin.DotNet10.Subengine.GetVersion( ICancellable.NonCancellable ) );
    static readonly Lazy<string?> LazyVersionDotNet11 = new( DotNETPlugin.DotNet11.Subengine.GetVersion( ICancellable.NonCancellable ) );
    static readonly Lazy<string?> LazyVersionDotNetFramework = new( DotNETPlugin.DotNetFramework.Subengine.GetVersion( ICancellable.NonCancellable ) );

    public static string? DotNet10 { get; } = LazyVersionDotNet10.Value;
    public static string? DotNetFramework { get; } = LazyVersionDotNetFramework.Value;
    public static string ReSharp { get; } = "1.0.6";
    public static string Scout { get; } = "0.8.0";
    public static string LokadUtf8Regex { get; } = "0.5.0";
    public static string GregsEx { get; } = "0.7.2";
    public static string CorvusEcma262 { get; } = "1.0.15";
    public static string FuzzyRegex { get; } = "1.2.0";
    public static string? DotNet11 { get; } = LazyVersionDotNet11.Value;
    public static string Regine { get; } = "0.3.1";
}
