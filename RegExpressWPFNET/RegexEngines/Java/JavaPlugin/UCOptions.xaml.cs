using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Windows;
using System.Windows.Controls;


namespace JavaPlugin
{
    /// <summary>
    /// Interaction logic for UCOptions.xaml
    /// </summary>
    public partial class UCOptions : UserControl
    {
        internal event EventHandler<RegexEngineOptionsChangedArgs>? Changed;

        bool IsFullyLoaded = false;
        int ChangeCounter = 0;
        Options Options = new( );

        public UCOptions( )
        {
            InitializeComponent( );

            DataContext = Options;
        }

        private void UserControl_Loaded( object sender, RoutedEventArgs e )
        {
            if( IsFullyLoaded ) return;

            IsFullyLoaded = true;

            UpdateUI( );
        }


        void Notify( bool preferImmediateReaction )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            Changed?.Invoke( null, new RegexEngineOptionsChangedArgs { PreferImmediateReaction = preferImmediateReaction } );
        }

        private void cbx_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );

            Notify( preferImmediateReaction: true );
        }

        private void CheckBox_Changed( object sender, RoutedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        private void TextBox_Changed( object sender, TextChangedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        void UpdateUI( )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            try
            {
                ++ChangeCounter;

                PackageEnum package = Options.Package;

                bool is_regex = package == PackageEnum.regex;
                bool is_re2j = package == PackageEnum.re2j;
                bool is_safere = package == PackageEnum.safere;
                bool is_reggie = package == PackageEnum.reggie;
                bool is_joni = package == PackageEnum.joni;
                bool is_regulator = package == PackageEnum.regulator;
                bool is_corvus_ecma262 = package == PackageEnum.corvus_ecma262;

                pnlCommon.Display( is_regex || is_re2j || is_safere || is_reggie );

                CANON_EQ.Display( is_regex );
                COMMENTS.Display( is_regex || is_safere );
                LITERAL.Display( is_regex || is_safere || is_reggie );
                UNICODE_CASE.Display( is_regex || is_safere );
                UNICODE_CHARACTER_CLASS.Display( is_regex || is_safere || is_reggie );
                UNIX_LINES.Display( is_regex || is_safere );
                DISABLE_UNICODE_GROUPS.Display( is_re2j );
                LONGEST_MATCH.Display( is_re2j );

                pnlRegion.Display( is_regex || is_safere );
                pnlReggie.Display( is_reggie );
                pnlJoni.Display( is_joni );

                lblKind.Display( is_regulator );
                cbxKind.Display( is_regulator );
                lblByteFrequencies.Display( is_regulator );
                cbxByteFrequencies.Display( is_regulator );
                pnlRegulatorRe2.Display( is_regulator && Options.Kind == KindEnum.RE2 );
                pnlRegulatorRust.Display( is_regulator && Options.Kind == KindEnum.Rust );
                pnlRegulatorJava.Display( is_regulator && Options.Kind == KindEnum.Java );
                pnlRegulatorTrinoJoni.Display( is_regulator && Options.Kind == KindEnum.TrinoJoni );
                pnlRegulatorTrinoLike.Display( is_regulator && Options.Kind == KindEnum.TrinoLike );
                pnlCorvusEcma.Display( is_corvus_ecma262 );
            }
            finally
            {
                --ChangeCounter;
            }
        }

        internal void SetOptions( Options options )
        {
            if( object.ReferenceEquals( options, Options ) ) DataContext = null;
            Options = options;
            DataContext = Options;

            UpdateUI( );
        }

        internal string GetSelectedPackageTitle( )
        {
            return Options.Package switch
            {
                PackageEnum.regex => "regex",
                PackageEnum.re2j => "RE2/J",
                PackageEnum.safere => "SafeRE",
                PackageEnum.reggie => "Reggie",
                PackageEnum.joni => "Joni",
                PackageEnum.regulator => "regulator",
                _ => "Unknown"
            };
        }
    }
}
