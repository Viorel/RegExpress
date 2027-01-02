using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace JavaScriptPlugin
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

            WebView2.Subengine.StartGetVersion( SetWebView2Version );

            UpdateUI( );
        }

        void Notify( bool preferImmediateReaction )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            Changed?.Invoke( null, new RegexEngineOptionsChangedArgs { PreferImmediateReaction = preferImmediateReaction } );
        }

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        void UpdateUI( )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            try
            {
                ++ChangeCounter;

                bool is_WebView2 = Options.Runtime == RuntimeEnum.WebView2;
                bool is_NodeJs = Options.Runtime == RuntimeEnum.NodeJs;
                bool is_bun = Options.Runtime == RuntimeEnum.Bun;
                bool is_SpiderMonkey = Options.Runtime == RuntimeEnum.SpiderMonkey;
                bool is_QuickJs = Options.Runtime == RuntimeEnum.QuickJs;
                bool is_RE2JS = Options.Runtime == RuntimeEnum.RE2JS;
                bool is_RegexPlus = Options.Runtime == RuntimeEnum.RegexPlus;
                bool is_jint = Options.Runtime == RuntimeEnum.Jint;

                pnlWebView2.Display( is_WebView2 );
                pnlNodeJs.Display( is_NodeJs);
                pnlBun.Display( is_bun);
                pnlSpiderMonkey.Display( is_SpiderMonkey);
                pnlQuickJs.Display( is_QuickJs );
                pnlRE2JS.Display( is_RE2JS );
                pnlRegexPlus.Display( is_RegexPlus);
                pnlJint.Display( is_jint );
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

        void SetWebView2Version( string? version )
        {
            if( string.IsNullOrWhiteSpace( version ) ) return;

            Dispatcher.BeginInvoke( ( ) =>
            {
                ComboBoxItem cbi = cbxRuntime.Items.OfType<ComboBoxItem>( ).Single( i => (string)i.Tag == "WebView2" );

                cbi.Content = $"WebView2 {version}";
            } );
        }

        private void Child_Changed( object sender, RegexEngineOptionsChangedArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: e.PreferImmediateReaction );
        }
    }
}
