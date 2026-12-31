using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ZigPlugin.RegexDashZig
{
    /// <summary>
    /// Interaction logic for UCRegexDashZig.xaml
    /// </summary>
    public partial class UCSuboptions : UserControl
    {
        public event EventHandler<RegexEngineOptionsChangedArgs>? Changed;

        public UCSuboptions( )
        {
            InitializeComponent( );
        }

        private void UserControl_Loaded( object sender, RoutedEventArgs e )
        {
            UpdateUI( );
        }

        void UpdateUI( )
        {
            if( this.DataContext is Options options )
            {
                bool is_pcre = options.RegexDashZigDialect == RegexDashZigDialectEnum.pcre;

                whole.IsEnabled = is_pcre;
                pnlPcre.IsEnabled = is_pcre;
            }
        }

        void Notify( bool preferImmediateReaction )
        {
            Changed?.Invoke( null, new RegexEngineOptionsChangedArgs { PreferImmediateReaction = preferImmediateReaction } );
        }

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        private void CheckBox_Changed( object sender, RoutedEventArgs e )
        {
            Notify( preferImmediateReaction: true );
        }

        private void TextBox_TextChanged( object sender, TextChangedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }
    }
}
