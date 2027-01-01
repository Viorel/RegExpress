using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;


namespace StdPlugin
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

        private void cbxCompiler_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void cbxGrammar_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void cbxLocale_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void CheckBox_Changed( object sender, RoutedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        private void TextBox_TextChanged( object sender, TextChangedEventArgs e )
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

                bool is_MSVC = Options.Compiler == CompilerEnum.MSVC;
                bool is_GCC = Options.Compiler == CompilerEnum.GCC;
                bool is_SRELL = Options.Compiler == CompilerEnum.SRELL;
                bool is_SRELL_LINEAR = Options.Compiler == CompilerEnum.SRELL_LINEAR;

                pnlMSVC.Display( is_MSVC );
                pnlGCC.Display( is_GCC );
                pnlSRELL.Display( is_SRELL );
                pnlSRELL_LINEAR.Display( is_SRELL_LINEAR );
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

        private void Child_Changed( object sender, RegexEngineOptionsChangedArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: e.PreferImmediateReaction );
        }
    }
}
