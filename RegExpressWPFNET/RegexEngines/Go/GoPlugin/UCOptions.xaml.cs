using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Windows;
using System.Windows.Controls;


namespace GoPlugin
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

        private void CheckBox_Changed( object sender, RoutedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        internal void SetOptions( Options options )
        {
            if( object.ReferenceEquals( options, Options ) ) DataContext = null;
            Options = options;
            DataContext = Options;

            UpdateUI( );
        }

        private void UpdateUI( )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            try
            {
                ++ChangeCounter;

                bool is_regexp = Options.Package == PackageEnum.regexp;
                bool is_regexp2 = Options.Package == PackageEnum.regexp2;
                bool is_rexa = Options.Package == PackageEnum.rexa;
                bool is_coregex = Options.Package == PackageEnum.coregex;
                bool is_onigmo = Options.Package == PackageEnum.onigmo;
                bool is_tre = Options.Package == PackageEnum.tre;
                bool is_goEcmaRegexp = Options.Package == PackageEnum.goEcmaRegexp;
                bool is_re7 = Options.Package == PackageEnum.re7;
                bool is_corvus_ecma = Options.Package == PackageEnum.corvus_ecma262;

                cbxPosix.Display( is_regexp );
                cbxLongest.Display( is_regexp || is_rexa || is_coregex );
                cbxLiteral.Display( is_regexp || is_rexa || is_coregex );

                pnlRegexp2Flags.Display( is_regexp2 );
                pnlRexaFlags.Display( is_rexa );
                pnlCoregex.Display( is_coregex );
                pnlOnigmo.Display( is_onigmo );
                pnlTre.Display( is_tre );
                pnlGoEcmaRegexp.Display( is_goEcmaRegexp );

                cbxSyntax.Display( is_re7 );
                pnlRe7_Regexp.Display( is_re7 && Options.Syntax == SyntaxEnum.regexp );
                pnlRe7_Ecma.Display( is_re7 && Options.Syntax == SyntaxEnum.ecma );

                pnlCorvusEcma.Display( is_corvus_ecma );
            }
            finally
            {
                --ChangeCounter;
            }
        }

        private void cbx_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            Notify( preferImmediateReaction: true );

            UpdateUI( );
        }

        private void tb_TextChanged( object sender, TextChangedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }
    }
}
