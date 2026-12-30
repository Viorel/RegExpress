using RegExpressLibrary;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Controls;
using ZigPlugin.Spectra;


namespace ZigPlugin;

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

    public override string Kind => "Zig";

    public override string Version => Versions.Zig;

    public override string Name => "Zig";

    public override string Subtitle => $"Zig ({Options.Library switch
    {
        RegexLibraryEnum.ZigRegex => "zig-regex",
        RegexLibraryEnum.Mvzr => "mvzr",
        RegexLibraryEnum.Pzre => "PZRE",
        RegexLibraryEnum.EziGex => "ezi-gex",
        RegexLibraryEnum.Zoptia0regex => "zoptia0regex",
        RegexLibraryEnum.Z_Regex => "z-regex",
        RegexLibraryEnum.ZRegex => "zregex",
        RegexLibraryEnum.RegexDotZig => "regex.zig",
        RegexLibraryEnum.Spectra => "spectra",
        RegexLibraryEnum.StdxRegex => "stdx.regex",
        RegexLibraryEnum.RegexDashZig => "regex-zig",
        _ => "Unknown"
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
        List<FeatureMatrixVariant> variants = [];

        Engine engine;

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = false, unicode_sets = false, ecmascript = false } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = true, unicode_sets = false, ecmascript = false } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex (“u”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = false, unicode_sets = true, ecmascript = false } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex (“v”)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = true, unicode_sets = true, ecmascript = false } };
        variants.Add( new FeatureMatrixVariant( "zig-regex (“uv”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = false, unicode_sets = false, ecmascript = true } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex (ecma)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = true, unicode_sets = false, ecmascript = true } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex (ecma, “u”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = false, unicode_sets = true, ecmascript = true } };
        //variants.Add( new FeatureMatrixVariant( "zig-regex (ecma, “v”)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZigRegex, unicode = true, unicode_sets = true, ecmascript = true } };
        variants.Add( new FeatureMatrixVariant( "zig-regex (ecma, “uv”)", engine ) );


        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Mvzr } };
        variants.Add( new FeatureMatrixVariant( "mvzr", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Pzre } };
        variants.Add( new FeatureMatrixVariant( "PZRE", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.EziGex, unicode = true, case_fold = CaseFoldEnum.full } };
        variants.Add( new FeatureMatrixVariant( "ezi-gex", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Zoptia0regex, posix = false, longest = false } };
        variants.Add( new FeatureMatrixVariant( "zoptia0regex", engine ) );


        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Z_Regex, unicode = false, v = false } };
        //variants.Add( new FeatureMatrixVariant( "z-regex (no “uv” flags)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Z_Regex, unicode = true, v = false } };
        //variants.Add( new FeatureMatrixVariant( "z-regex (“u” flag)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Z_Regex, unicode = false, v = true, possessive = true } };
        variants.Add( new FeatureMatrixVariant( "z-regex (“v”)", engine ) );

        
        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.ZRegex } };
        variants.Add( new FeatureMatrixVariant( "zregex", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Regex_Zig, ascii = true } };
        //variants.Add( new FeatureMatrixVariant( "regex.zig (ascii)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDotZig, ascii = false } };
        variants.Add( new FeatureMatrixVariant( "regex.zig", engine ) );


        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.rust, unicode = false, unicode_sets = false, utf8 = false } }; // ('unicode_sets' cannot be true)
        //variants.Add( new FeatureMatrixVariant( "spectra (rust)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.rust, unicode = true, unicode_sets = false, utf8 = true } }; // ('unicode_sets' cannot be true)
        variants.Add( new FeatureMatrixVariant( "spectra (rust, “u”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.ecmascript, unicode = false, unicode_sets = false, utf8 = true } }; // ('utf8' cannot be false)
        //variants.Add( new FeatureMatrixVariant( "spectra (ecma)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.ecmascript, unicode = true, unicode_sets = false, utf8 = true } }; // ('utf8' cannot be false)
        //variants.Add( new FeatureMatrixVariant( "spectra (ecma u)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.ecmascript, unicode = false, unicode_sets = true, utf8 = true } }; // ('utf8' cannot be false)
        //variants.Add( new FeatureMatrixVariant( "spectra (ecma v)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.Spectra, Dialect = DialectEnum.ecmascript, unicode = true, unicode_sets = true, utf8 = true } }; // ('utf8' cannot be false)
        variants.Add( new FeatureMatrixVariant( "spectra (ecma, “uv”)", engine ) );

        
        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.StdxRegex } };
        variants.Add( new FeatureMatrixVariant( "stdx.regex", engine ) );


        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.oniguruma, utf8 = true, unicode = true } };
        //variants.Add( new FeatureMatrixVariant( "regex-zig (“oniguruma”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.posix_bre, utf8 = true, unicode = true } };
        //variants.Add( new FeatureMatrixVariant( "regex-zig (“posix_bre”)", engine ) );

        //engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.posix_ere, utf8 = true, unicode = true } };
        //variants.Add( new FeatureMatrixVariant( "regex-zig (“posix_ere”)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.pcre, utf8 = true, unicode = true } };
        variants.Add( new FeatureMatrixVariant( "regex-zig (“pcre”)", engine ) );

        engine = new ( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.rust, utf8 = true, unicode = true } };
        variants.Add( new FeatureMatrixVariant( "regex-zig (“rust”)", engine ) );

        engine = new( ) { Options = new Options { Library = RegexLibraryEnum.RegexDashZig, RegexDashZigDialect = RegexDashZigDialectEnum.perl, utf8 = true, unicode = true } };
        variants.Add( new FeatureMatrixVariant( "regex-zig (“perl”)", engine ) );

        return variants;
    }

    public override void SetIgnoreCase( bool yes )
    {
        Options.case_insensitive = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetIgnorePatternWhitespace( bool yes )
    {
        Options.extended = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetCollectCaptures( bool yes )
    {
    }

    public override void SetStickyMode( bool yes )
    {
        Options.sticky = yes;
        Options.Anchor = yes ? AnchorEnum.start : AnchorEnum.no;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override RegexSubengine GetSubengine( )
    {
        return Options.Library switch
        {
            RegexLibraryEnum.ZigRegex => new SubengineZigRegex( Options ),
            RegexLibraryEnum.Mvzr => new SubengineMvzr( Options ),
            RegexLibraryEnum.Pzre => new SubenginePzre( Options ),
            RegexLibraryEnum.EziGex => new SubengineEziGex( Options ),
            RegexLibraryEnum.Zoptia0regex => new SubengineZoptia0regex( Options ),
            RegexLibraryEnum.Z_Regex => new SubengineZ_Regex( Options ),
            RegexLibraryEnum.ZRegex => new SubengineZRegex( Options ),
            RegexLibraryEnum.RegexDotZig => new SubengineRegexDotZig( Options ),
            RegexLibraryEnum.Spectra => new SubengineSpectra( Options ),
            RegexLibraryEnum.StdxRegex => new SubengineStdxRegex( Options ),
            RegexLibraryEnum.RegexDashZig => new RegexDashZig.SubengineRegexDashZig( Options ),
            _ => throw new InvalidOperationException( ),
        };
    }

    #endregion

    private void OptionsControl_Changed( object? sender, RegexEngineOptionsChangedArgs args )
    {
        InvokeOptionsChanged( args );
    }
}
