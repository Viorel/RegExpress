using RegExpressLibrary;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace RustPlugin.FancyRegex
{
    /// <summary>
    /// Interaction logic for UCSpectra.xaml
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
                bool use_builder = options.UseBuilder;

                pnlBuilderOptions.IsEnabled = use_builder;
                pnlBuilderOptions.Opacity = use_builder ? 1 : 0.75;

                if( use_builder )
                {
                    pnlBuilderOptions.ClearValue( DataContextProperty ); // (to use inherited context)
                }
                else
                {
                    pnlBuilderOptions.DataContext = new Options( ); // (to show defaults)
                }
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
            Notify( preferImmediateReaction: false );
        }

        private void TextBox_TextChanged( object sender, TextChangedEventArgs e )
        {
            Notify( preferImmediateReaction: false );
        }

        private void CheckBoxUseBuilder_Changed( object sender, RoutedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: false );
        }
    }
}
