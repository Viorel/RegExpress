using RegExpressLibrary;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Controls;


namespace PythonPlugin;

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

    public override string Kind => "Python";

    public override string Version => Versions.Python;

    public override string Name => "Python";

    public override string Subtitle => $"{Name} ({Options.Module switch
    {
        ModuleEnum.re => "re",
        ModuleEnum.regex => "regex",
        ModuleEnum.real_regex => "real",
        ModuleEnum.corvus_ecma262 => "corvus_ecma262",
        _ => "unknown"
    }})";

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
            new FeatureMatrixVariant("re", new Engine( ) { Options = new Options { Module = ModuleEnum.re, VERSION0 = false, VERSION1 = false } }),

            //new FeatureMatrixVariant("regex V0", new Engine( ) { Options = new Options { Module = ModuleEnum.regex, POSIX = false, VERSION0 = true, VERSION1 = false } }),
            new FeatureMatrixVariant("regex V1", new Engine( ) { Options = new Options { Module = ModuleEnum.regex, POSIX = false, VERSION0 = false, VERSION1 = true } }),
            new FeatureMatrixVariant("regex V1 (posix)", new Engine( ) { Options = new Options { Module = ModuleEnum.regex, POSIX = true, VERSION0 = false, VERSION1 = true } }),

            //new FeatureMatrixVariant("real-regex (ASCII)", new Engine( ) { Options = new Options { Module = ModuleEnum.real_regex, VERSION0 = false, VERSION1 = false, ASCII = true } }),
            new FeatureMatrixVariant("real-regex", new Engine( ) { Options = new Options { Module = ModuleEnum.real_regex, VERSION0 = false, VERSION1 = false, ASCII = false } }),

            //new FeatureMatrixVariant("corvus", new Engine( ) { Options = new Options { Module = ModuleEnum.corvus_ecma262, d = true, g = true, UNICODE = false, v = false } }),
            //new FeatureMatrixVariant("corvus (“u”)", new Engine( ) { Options = new Options { Module = ModuleEnum.corvus_ecma262, d = true, g = true, UNICODE = true, v = false } }),
            new FeatureMatrixVariant("corvus (“v”)", new Engine( ) { Options = new Options { Module = ModuleEnum.corvus_ecma262, d = true, g = true, UNICODE = false, v = true } }),
        ];
    }

    public override void SetIgnoreCase( bool yes )
    {
        Options.IGNORECASE = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetIgnorePatternWhitespace( bool yes )
    {
        Options.VERBOSE = yes;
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
        return Options.Module switch
        {
            ModuleEnum.re => new Re.Subengine( Options ),
            ModuleEnum.regex => new PyRegex.Subengine( Options ),
            ModuleEnum.real_regex => new RealRegex.Subengine( Options ),
            ModuleEnum.corvus_ecma262 => new CorvusEcma262.Subengine( Options ),
            _ => throw new NotImplementedException( ),
        };
    }

    #endregion

    private void OptionsControl_Changed( object? sender, RegexEngineOptionsChangedArgs args )
    {
        InvokeOptionsChanged( args );
    }
}
