using RegExpressLibrary;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Controls;


namespace DotNETPlugin;

class Engine : RegexEngine
{
    readonly Lazy<UCOptions> mOptionsControl;

    public Engine( )
    {
        mOptionsControl = new Lazy<UCOptions>( ( ) =>
        {
            UCOptions oc = new( );
            oc.SetOptions( Options );
            oc.Changed += OptionsControl_Changed;

            return oc;
        } );
    }

    public Options Options
    {
        get;
        set
        {
            field = value;

            if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( field );
        }
    } = new( );

    #region RegexEngine

    public override string Kind => ".NET";

    public override string Version => ""; // (versions are displayed for each class)

    public override string Name => ".NET";

    public override string Subtitle => $"{Options.Class switch
    {
        ClassEnum.DotNet10 => ".NET 10",
        ClassEnum.DotNetFramework => ".NET Framework 4.8",
        ClassEnum.ReSharp => "RE#",
        ClassEnum.Scout => "Scout",
        ClassEnum.LokadUtf8Regex => "Lokad",
        ClassEnum.GregsEx => "GregsEx",
        ClassEnum.CorvusEcma262 => "CorvusEcma262",
        ClassEnum.FuzzyRegex => "FuzzyRegex",
        ClassEnum.DotNet11 => ".NET 11",
        ClassEnum.Regine => "Regine",
        _ => "unknown"
    }}";

    public override string? NoteForCaptures => null;

    public override Control GetOptionsControl( ) => mOptionsControl.Value;

    public override string? ExportOptions( ) => JsonSerializer.Serialize( Options, JsonUtilities.JsonOptions );

    public override void ImportOptions( string? json )
    {
        if( string.IsNullOrWhiteSpace( json ) )
        {
            Options = new Options( );
        }
        else
        {
            try
            {
                Options = JsonSerializer.Deserialize<Options>( json, JsonUtilities.JsonOptions )!;
            }
            catch
            {
                // ignore versioning errors, for example
                if( Debugger.IsAttached ) Debugger.Break( );

                Options = new Options( );
            }
        }
    }

    public override IReadOnlyList<FeatureMatrixVariant> GetFeatureMatrices( )
    {
        return
            [

                // (".NET Framework" not included)

                new FeatureMatrixVariant( "Regex .NET 11", new Engine{ Options = new Options { Class = ClassEnum.DotNet11 } } ),
                new FeatureMatrixVariant( "Regex .NET 10", new Engine{ Options = new Options { Class = ClassEnum.DotNet10 } } ),

                new FeatureMatrixVariant( "RE#", new Engine{ Options = new Options { Class = ClassEnum.ReSharp } } ),
                new FeatureMatrixVariant( "Scout (Unicode)", new Engine{ Options = new Options { Class = ClassEnum.Scout, UnicodeClasses = true } } ),
                new FeatureMatrixVariant( "Lokad Utf8Regex", new Engine{ Options = new Options { Class = ClassEnum.LokadUtf8Regex, CultureInvariant = true } } ),

                //new FeatureMatrixVariant( "GregsEx (ECMA)", new Engine{ Options = new Options { Class = ClassEnum.GregsEx, Global = true, HasIndices = true, UseDotnetUnicode = false, UnicodeSets = false } } ),
                //new FeatureMatrixVariant( "GregsEx (ECMA, “u”)", new Engine{ Options = new Options { Class = ClassEnum.GregsEx, Global = true, HasIndices = true, UseDotnetUnicode = true, UnicodeSets = false } } ),
                new FeatureMatrixVariant( "GregsEx (ECMA, “v”)", new Engine{ Options = new Options { Class = ClassEnum.GregsEx, GregsExProfile = GregsExProfileEnum.EcmaScript, Global = true, HasIndices = true, UseDotnetUnicode = false, UnicodeSets = true } } ),
                new FeatureMatrixVariant( "GregsEx (Xsd)", new Engine{ Options = new Options { Class = ClassEnum.GregsEx, GregsExProfile = GregsExProfileEnum.Xsd } } ),
                new FeatureMatrixVariant( "GregsEx (XPath)", new Engine{ Options = new Options { Class = ClassEnum.GregsEx, GregsExProfile = GregsExProfileEnum.XPath } } ),

                //new FeatureMatrixVariant( "CorvusEcma262", new Engine{ Options = new Options { Class = ClassEnum.CorvusEcma262, Global = true, HasIndices = true, UseDotnetUnicode = false, UnicodeSets = false } } ),
                //new FeatureMatrixVariant( "CorvusEcma262 (“u”)", new Engine{ Options = new Options { Class = ClassEnum.CorvusEcma262, Global = true, HasIndices = true, UseDotnetUnicode = true, UnicodeSets = false } } ),
                new FeatureMatrixVariant( "CorvusEcma262 (“v”)", new Engine{ Options = new Options { Class = ClassEnum.CorvusEcma262, Global = true, HasIndices = true, UseDotnetUnicode = false, UnicodeSets = true } } ),
                
                //new FeatureMatrixVariant( "Fuzzy (V0, no fc)", new Engine{ Options = new Options { Class = ClassEnum.FuzzyRegex, UseDotnetUnicode = true, FullCase = false, Version0 = true, Version1 = false } } ),
                //new FeatureMatrixVariant( "Fuzzy (V0, fc)", new Engine{ Options = new Options { Class = ClassEnum.FuzzyRegex, UseDotnetUnicode = true, FullCase = true, Version0 = true,Version1 = false } } ),
                new FeatureMatrixVariant( "FuzzyRegex (V1)", new Engine{ Options = new Options { Class = ClassEnum.FuzzyRegex, UseDotnetUnicode = true, FullCase = true, Version0 = false, Version1 = true } } ),

                //new FeatureMatrixVariant( "Regine",        new Engine{ Options = new Options { Class = ClassEnum.Regine, Global = true, HasIndices = true, UnicodeClasses = false, UnicodeSets = false } } ),
                //new FeatureMatrixVariant( "Regine (“u”)",  new Engine{ Options = new Options { Class = ClassEnum.Regine, Global = true, HasIndices = true, UnicodeClasses = true, UnicodeSets = false } } ),
                new FeatureMatrixVariant( "Regine (“v”)",  new Engine{ Options = new Options { Class = ClassEnum.Regine, Global = true, HasIndices = true, UnicodeClasses = false, UnicodeSets = true } } ),
            ];
    }

    public override void SetIgnoreCase( bool yes )
    {
        Options.IgnoreCase = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( Options );
    }

    public override void SetIgnorePatternWhitespace( bool yes )
    {
        Options.IgnorePatternWhitespace = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( Options );
    }

    public override void SetCollectCaptures( bool yes )
    {
        //Options.ExplicitCapture = !yes;
        //if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( Options );
    }

    public override void SetStickyMode( bool yes )
    {
        Options.Sticky = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( Options );
    }

    public override RegexSubengine GetSubengine( )
    {
        return Options.Class switch
        {
            ClassEnum.DotNet10 => new DotNet10.Subengine( Options ),
            ClassEnum.DotNetFramework => new DotNetFramework.Subengine( Options ),
            ClassEnum.ReSharp => new ReSharp.Subengine( Options ),
            ClassEnum.Scout => new Scout.Subengine( Options ),
            ClassEnum.LokadUtf8Regex => new LokadUtf8Regex.Subengine( Options ),
            ClassEnum.GregsEx => new GregsEx.Subengine( Options ),
            ClassEnum.CorvusEcma262 => new CorvusEcma262.Subengine( Options ),
            ClassEnum.FuzzyRegex => new FuzzyRegex.Subengine( Options ),
            ClassEnum.DotNet11 => new DotNet11.Subengine( Options ),
            ClassEnum.Regine => new Regine.Subengine( Options ),
            _ => throw new InvalidOperationException( )
        };
    }

    #endregion

    private void OptionsControl_Changed( object? sender, RegexEngineOptionsChangedArgs args )
    {
        InvokeOptionsChanged( args );
    }
}
