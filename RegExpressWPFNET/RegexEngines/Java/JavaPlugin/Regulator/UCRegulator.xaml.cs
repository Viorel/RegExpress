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

namespace JavaPlugin.Regulator
{
    /// <summary>
    /// Interaction logic for UC_Regulator.xaml
    /// </summary>
    public partial class UCRegulator : UserControl
    {
        public event EventHandler<RegexEngineOptionsChangedArgs>? Changed;

        public UCRegulator( )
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
                pnlRe2.Display( options.Kind == KindEnum.RE2 );
                pnlRust.Display( options.Kind == KindEnum.Rust );
                pnlJava.Display( options.Kind == KindEnum.Java );
                pnlTrinoJoni.Display( options.Kind == KindEnum.TrinoJoni );
                pnlTrinoLike.Display( options.Kind == KindEnum.TrinoLike );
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
