using RegExpressLibrary;
using RegExpressLibrary.SyntaxColouring;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Controls;


namespace RustPlugin;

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

    public override string Kind => "Rust";

    public override string Version => Versions.Rust;

    public override string Name => "Rust";

    public override string Subtitle => $"{Name} ({Options.crate switch
    {
        CrateEnum.regex => "regex",
        CrateEnum.regex_lite => "regex-lite",
        CrateEnum.fancy_regex => "fancy",
        CrateEnum.regress => "regress",
        CrateEnum.resharp => "resharp",
        CrateEnum.anre => "anre",
        CrateEnum.real_regex => "real",
        CrateEnum.java_regex => "java_regex",
        CrateEnum.regexr => "regexr",
        CrateEnum.rexile => "rexile",
        CrateEnum.iregexp_rs => "iregexp-rs",
        CrateEnum.ferroni => "ferroni",
        CrateEnum.rusty_expressions => "rusty_expressions",
        CrateEnum.derivre => "derivre",
        CrateEnum.corvus_ecma262 => "corvus_ecma262",
        _ => "unknown"
    }})";

    public override string? NoteForCaptures => Options.crate switch
    {
        CrateEnum.rusty_expressions => "for “(?@...)” groups",
        _ => null
    };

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

            if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.UpdateUI( );
        }
    }

    public override IReadOnlyList<FeatureMatrixVariant> GetFeatureMatrices( )
    {
        return
        [
            new FeatureMatrixVariant("regex (“u”)", new Engine( ) { Options = new Options { crate = CrateEnum.regex, UseBuilder = true, unicode = true, octal = true } }),
            new FeatureMatrixVariant("regex-lite", new Engine( ) { Options = new Options { crate = CrateEnum.regex_lite, UseBuilder = true } }),
            //new FeatureMatrixVariant("fancy-regex (onig. “u”)", new Engine( ) { Options = new Options { crate = CrateEnum.fancy_regex, UseBuilder = true, unicode = true, oniguruma_mode = true, optimize = true } }),
            new FeatureMatrixVariant("fancy-regex (“u”)", new Engine( ) { Options = new Options { crate = CrateEnum.fancy_regex, UseBuilder = true, unicode = true, oniguruma_mode = false, optimize = true } }),
            new FeatureMatrixVariant("regress (“uv”)", new Engine( ) { Options = new Options { crate = CrateEnum.regress, unicode = true, unicode_sets = true } }), // currently 'ignore_whitespace' not supported
            new FeatureMatrixVariant("resharp (“Full”)", new Engine( ) { Options = new Options { crate = CrateEnum.resharp, implicit_captures = true, UnicodeMode = UnicodeModeEnum.Full } }),
            new FeatureMatrixVariant("anre", new Engine( ) { Options = new Options { crate = CrateEnum.anre } }),
            //new FeatureMatrixVariant("real-regex", new Engine( ) { Options = new Options { crate = CrateEnum.real_regex, UseRegexBuilder = true, unicode = false } }),
            new FeatureMatrixVariant("real-regex (“u”)", new Engine( ) { Options = new Options { crate = CrateEnum.real_regex, UseBuilder = true, unicode = true } }),
            new FeatureMatrixVariant("java_regex (“uU”)", new Engine( ) { Options = new Options { crate = CrateEnum.java_regex, unicode = true, unicode_sets = true, d = false, l = false } }),
            new FeatureMatrixVariant("regexr", new Engine( ) { Options = new Options { crate = CrateEnum.regexr, UseBuilder = true } }),
            new FeatureMatrixVariant("rexile", new Engine( ) { Options = new Options { crate = CrateEnum.rexile } }),
            new FeatureMatrixVariant("iregexp-rs", new Engine( ) { Options = new Options { crate = CrateEnum.iregexp_rs, MatchMode = MatchModeEnum.Full } }),
            new FeatureMatrixVariant("ferroni", new Engine( ) { Options = new Options { crate = CrateEnum.ferroni, OnigSyntaxType = OnigSyntaxTypeEnum.OnigSyntaxOniguruma, CAPTURE_GROUP = true } }),
            new FeatureMatrixVariant("rusty_expressions", new Engine( ) { Options = new Options { crate = CrateEnum.rusty_expressions, OnigSyntaxType = OnigSyntaxTypeEnum.OnigSyntaxOniguruma, CAPTURE_GROUP = true } }),
            new FeatureMatrixVariant("derivre", new Engine( ) { Options = new Options { crate = CrateEnum.derivre } }),
            new FeatureMatrixVariant("corvus_ecma262 (“v”)", new Engine( ) { Options = new Options { crate = CrateEnum.corvus_ecma262, has_indices = true, global = true, unicode = false, unicode_sets = true } }),
        ];
    }

    public override void SetIgnoreCase( bool yes )
    {
        Options.case_insensitive = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetIgnorePatternWhitespace( bool yes )
    {
        Options.ignore_whitespace = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override void SetCollectCaptures( bool yes )
    {
    }

    public override void SetStickyMode( bool yes )
    {
        Options.sticky = yes;
        if( mOptionsControl.IsValueCreated ) mOptionsControl.Value.SetOptions( mOptions );
    }

    public override RegexSubengine GetSubengine( )
    {
        return Options.crate switch
        {
            CrateEnum.regex => new RustRegex.Subengine( Options ),
            CrateEnum.regex_lite => new RegexLite.Subengine( Options ),
            CrateEnum.fancy_regex => new FancyRegex.Subengine( Options ),
            CrateEnum.regress => new Regress.Subengine( Options ),
            CrateEnum.resharp => new Resharp.Subengine( Options ),
            CrateEnum.anre => new Anre.Subengine( Options ),
            CrateEnum.real_regex => new RealRegex.Subengine( Options ),
            CrateEnum.java_regex => new JavaRegex.Subengine( Options ),
            CrateEnum.regexr => new Regexr.Subengine( Options ),
            CrateEnum.rexile => new ReXile.Subengine( Options ),
            CrateEnum.iregexp_rs => new IRegexpRs.Subengine( Options ),
            CrateEnum.ferroni => new Ferroni.Subengine( Options ),
            CrateEnum.rusty_expressions => new RustyExpressions.Subengine( Options ),
            CrateEnum.derivre => new Derivre.Subengine( Options ),
            CrateEnum.corvus_ecma262 => new CorvusEcma262.Subengine( Options ),
            _ => throw new InvalidOperationException( )
        };
    }

    #endregion

    private void OptionsControl_Changed( object? sender, RegexEngineOptionsChangedArgs args )
    {
        InvokeOptionsChanged( args );
    }
}
