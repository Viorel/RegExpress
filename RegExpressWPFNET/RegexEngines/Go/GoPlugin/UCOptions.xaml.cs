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

                pnlRegexp.Display( is_regexp );
                pnlRegexp2.Display( is_regexp2 );
                pnlRexa.Display( is_rexa );
                pnlCoregex.Display( is_coregex );
                pnlOnigmoGoRegexp.Display( is_onigmo );
                pnlTre.Display( is_tre );
                pnlGoEcmaRegexp.Display( is_goEcmaRegexp );
                pnlRe7.Display( is_re7 );
                pnlCorvusEcmaRegexp.Display( is_corvus_ecma );
            }
            finally
            {
                --ChangeCounter;
            }
        }

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void Child_Changed( object sender, RegexEngineOptionsChangedArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: e.PreferImmediateReaction );
        }
    }
}
