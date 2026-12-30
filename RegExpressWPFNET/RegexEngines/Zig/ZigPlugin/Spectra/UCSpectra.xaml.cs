using RegExpressLibrary;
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

namespace ZigPlugin.Spectra
{
    /// <summary>
    /// Interaction logic for UCSpectra.xaml
    /// </summary>
    public partial class UCSpectra : UserControl
    {
        public event EventHandler<RegexEngineOptionsChangedArgs>? Changed;

        public UCSpectra( )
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
