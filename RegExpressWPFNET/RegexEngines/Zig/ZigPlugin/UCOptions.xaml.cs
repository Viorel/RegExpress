using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Windows;
using System.Windows.Controls;


namespace ZigPlugin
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

        void UpdateUI( )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            try
            {
                ++ChangeCounter;

                bool is_ZigRegex = Options.Library == RegexLibraryEnum.ZigRegex;
                bool is_Mvzr = Options.Library == RegexLibraryEnum.Mvzr;
                bool is_Pzre = Options.Library == RegexLibraryEnum.Pzre;
                bool is_EziGex = Options.Library == RegexLibraryEnum.EziGex;
                bool is_Zoptia0regex = Options.Library == RegexLibraryEnum.Zoptia0regex;
                bool is_z_regex = Options.Library == RegexLibraryEnum.Z_Regex;
                bool is_zregex = Options.Library == RegexLibraryEnum.ZRegex;
                bool is_regexDotZig = Options.Library == RegexLibraryEnum.RegexDotZig;
                bool is_spectra = Options.Library == RegexLibraryEnum.Spectra;
                bool is_stdxRegex = Options.Library == RegexLibraryEnum.StdxRegex;
                bool is_regexDashZig = Options.Library == RegexLibraryEnum.RegexDashZig;

                lblDialect.Display( is_spectra );
                cbxDialect.Display( is_spectra );
                lblAnchor.Display( is_spectra );
                cbxAnchor.Display( is_spectra );

                pnlZigRegexOptions.Display( is_ZigRegex );
                pnlMvzrOptions.Display( is_Mvzr );
                pnlPzreOptions.Display( is_Pzre );
                pnlEziGexOptions.Display( is_EziGex );
                pnlZoptia0regex.Display( is_Zoptia0regex );
                pnlZ_Regex.Display( is_z_regex );
                pnlZRegex.Display( is_zregex );
                pnlRegexDotZig.Display( is_regexDotZig );
                pnlSpectra.Display( is_spectra );
                pnlStdxRegex.Display( is_stdxRegex );
                pnlRegexDashZig.Display( is_regexDashZig );
            }
            finally
            {
                --ChangeCounter;
            }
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

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void CheckBox_Changed( object sender, RoutedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        private void tb_TextChanged( object sender, TextChangedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        private void Child_Changed( object sender, RegexEngineOptionsChangedArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: e.PreferImmediateReaction );
        }
    }
}
