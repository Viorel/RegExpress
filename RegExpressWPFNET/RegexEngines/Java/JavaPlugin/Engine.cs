using JavaPlugin.Regulator;
using RegExpressLibrary;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Controls;


namespace JavaPlugin;

class Engine : RegexEngine
{
    Options mOptions = new( );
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
        get
        {
            return mOptions;
        }
        set
        {
            mOptions = value;

            if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
        }
    }

    #region RegexEngine

    public override string Kind => "Java";

    public override string Version => Versions.Java;

    public override string Name => "Java";

    public override string Subtitle
    {
        get
        {
            string package = mOptionsControl.Value.GetSelectedPackageTitle( );

            return package == "regex" ? "Java" : $"Java ({package})";
        }
    }

    public override string? NoteForCaptures => null;

    public override Control GetOptionsControl( )
    {
        return mOptionsControl.Value;
    }

    public override string? ExportOptions( )
    {
        string json = JsonSerializer.Serialize( Options, JsonUtilities.JsonOptions );

        return json;
    }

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
            new FeatureMatrixVariant("regex",           new Engine( ) { Options = new Options { Package = PackageEnum.regex, CANON_EQ = true, UNICODE_CASE = true, UNICODE_CHARACTER_CLASS = true } }),
            new FeatureMatrixVariant("RE2/J",           new Engine( ) { Options = new Options { Package = PackageEnum.re2j } }),
            new FeatureMatrixVariant("SafeRE",          new Engine( ) { Options = new Options { Package = PackageEnum.safere, UNICODE_CASE = true, UNICODE_CHARACTER_CLASS = true } }),
            
            //new FeatureMatrixVariant("Reggie",        new Engine( ) { Options = new Options { Package = PackageEnum.reggie, UNICODE_CHARACTER_CLASS = false } }),
            new FeatureMatrixVariant("Reggie (“U”)",    new Engine( ) { Options = new Options { Package = PackageEnum.reggie, UNICODE_CHARACTER_CLASS = true } }),

            new FeatureMatrixVariant("Joni",            new Engine( ) { Options = new Options { Package = PackageEnum.joni, CAPTURE_GROUP = true } }),

            //new FeatureMatrixVariant("Regulator (re2) nu",    new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.RE2, DISABLE_UNICODE_GROUPS = true } }),
            //new FeatureMatrixVariant("Regulator (re2) a",     new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.RE2, DISABLE_UNICODE_GROUPS = false, AnyByteEscape = true } }),
            //new FeatureMatrixVariant("Regulator (re2) pe",    new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.RE2, DISABLE_UNICODE_GROUPS = false, PerlClasses = true } }),
            //new FeatureMatrixVariant("Regulator (re2) po",    new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.RE2, DISABLE_UNICODE_GROUPS = false, PosixSyntax = true } }),
            //new FeatureMatrixVariant("Regulator (re2)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.RE2, DISABLE_UNICODE_GROUPS = false } }),

            //new FeatureMatrixVariant("Regulator (rust)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Rust, UNICODE_CASE = false } }),
            //new FeatureMatrixVariant("Regulator (rust “u”)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Rust, UNICODE_CASE = true } }),

            //new FeatureMatrixVariant("Regulator (java)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Java, UNICODE_CASE = false, UNICODE_CHARACTER_CLASS = false } }),
            //new FeatureMatrixVariant("Regulator (java u)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Java, UNICODE_CASE = true, UNICODE_CHARACTER_CLASS = false } }),
            //new FeatureMatrixVariant("Regulator (java v)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Java, UNICODE_CASE = false, UNICODE_CHARACTER_CLASS = true } }),
            new FeatureMatrixVariant("Regulator (“java uv”)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.Java, UNICODE_CASE = true, UNICODE_CHARACTER_CLASS = true } }),
            //new FeatureMatrixVariant("Regulator (Trino Joni)", new Engine( ) { Options = new Options { Package = PackageEnum.regulator, Kind = KindEnum.TrinoJoni } }),

            //new FeatureMatrixVariant("corvus-ecma", new Engine( ) { Options = new Options { Package = PackageEnum.corvus_ecma262, d = true, g = true, UNICODE_CASE = false, UNICODE_CHARACTER_CLASS = false } }),
            //new FeatureMatrixVariant("corvus-ecma (“u”)", new Engine( ) { Options = new Options { Package = PackageEnum.corvus_ecma262, d = true, g = true, UNICODE_CASE = true, UNICODE_CHARACTER_CLASS = false } }),
            new FeatureMatrixVariant("corvus-ecma (“v”)", new Engine( ) { Options = new Options { Package = PackageEnum.corvus_ecma262, d = true, g = true, UNICODE_CASE = false, UNICODE_CHARACTER_CLASS = true } }),

        ];
    }

    public override void SetIgnoreCase( bool yes )
    {
        Options.CASE_INSENSITIVE = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetIgnorePatternWhitespace( bool yes )
    {
        Options.COMMENTS = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetCollectCaptures( bool yes )
    {
    }

    public override void SetStickyMode( bool yes )
    {
        Options.y = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override RegexSubengine GetSubengine( )
    {
        return Options.Package switch
        {
            PackageEnum.regex => new SubengineRegex( Options ),
            PackageEnum.re2j => new SubengineRE2J( Options ),
            PackageEnum.safere => new SubengineSafeRE( Options ),
            PackageEnum.reggie => new SubengineReggie( Options ),
            PackageEnum.joni => new SubengineJoni( Options ),
            PackageEnum.regulator => new SubengineRegulator( Options ),
            PackageEnum.corvus_ecma262 => new SubengineCorvusEcma262( Options ),
            _ => throw new NotImplementedException( ),
        };
    }

    #endregion

    private void OptionsControl_Changed( object? sender, RegexEngineOptionsChangedArgs args )
    {
        InvokeOptionsChanged( args );
    }
}
