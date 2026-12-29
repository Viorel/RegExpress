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
    /// Interaction logic for UC_RegexDashZig.xaml
    /// </summary>
    public partial class UC_RegexDashZig : UserControl
    {
        public event EventHandler<RegexEngineOptionsChangedArgs>? Changed;

        public UC_RegexDashZig( )
        {
            InitializeComponent( );
        }

        private void UserControl_Loaded( object sender, RoutedEventArgs e )
        {
            UpdateUI( );
        }

        void UpdateUI( )
        {
            Options? dc = this.DataContext as Options;
            if( dc != null )
            {
                bool is_pcre = dc.RegexDashZigDialect == RegexDashZigDialectEnum.pcre;

                whole.IsEnabled = is_pcre;
                pnlPcre.IsEnabled = is_pcre;
            }
        }

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Changed?.Invoke( this, new RegexEngineOptionsChangedArgs { PreferImmediateReaction = true } );
        }

        private void TextBox_TextChanged( object sender, TextChangedEventArgs e )
        {
            Changed?.Invoke( this, new RegexEngineOptionsChangedArgs { PreferImmediateReaction = false } );
        }
    }
}
