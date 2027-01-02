using RegExpressLibrary;
using RegExpressLibrary.UI;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace RustPlugin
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

        private void ComboBox_SelectionChanged( object sender, SelectionChangedEventArgs e )
        {
            UpdateUI( );
            Notify( preferImmediateReaction: true );
        }

        internal void UpdateUI( )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeCounter != 0 ) return;

            try
            {
                ++ChangeCounter;

                CrateEnum crate = Options.crate;
                bool use_builder = Options.UseBuilder;

                bool is_regex = crate == CrateEnum.regex;
                bool is_regex_lite = crate == CrateEnum.regex_lite;
                bool is_fancy = crate == CrateEnum.fancy_regex;
                bool is_regress = crate == CrateEnum.regress;
                bool is_resharp = crate == CrateEnum.resharp;
                bool is_anre = crate == CrateEnum.anre;
                bool is_real_regex = crate == CrateEnum.real_regex;
                bool is_java_regex = crate == CrateEnum.java_regex;
                bool is_regexr = crate == CrateEnum.regexr;
                bool is_rexile = crate == CrateEnum.rexile;
                bool is_iregexp_rs = crate == CrateEnum.iregexp_rs;
                bool is_ferroni = crate == CrateEnum.ferroni;
                bool is_rusty_expressions = crate == CrateEnum.rusty_expressions;
                bool is_derivre = crate == CrateEnum.derivre;
                bool is_corvus = crate == CrateEnum.corvus_ecma262;

                pnlRegex.Display( is_regex );
                pnlRegexLite.Display( is_regex_lite );
                pnlFancyRegex.Display( is_fancy );
                pnlRegress.Display( is_regress );
                pnlResharp.Display( is_resharp );
                pnlAnre.Display( is_anre );
                pnlRealRegex.Display( is_real_regex );
                pnlJavaRegex.Display( is_java_regex );
                pnlRegexr.Display( is_regexr );
                pnlReXile.Display( is_rexile );
                pnlIRegexpRs.Display( is_iregexp_rs );
                pnlFerroni.Display( is_ferroni );
                pnlRustyExpressions.Display( is_rusty_expressions );
                pnlCorvusEcma262.Display( is_corvus);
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
