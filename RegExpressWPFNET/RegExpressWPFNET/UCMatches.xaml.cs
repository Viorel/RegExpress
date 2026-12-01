using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.SyntaxColouring;
using RegExpressLibrary.UI;
using RegExpressWPFNET.Adorners;
using RegExpressWPFNET.Code;
using RegExpressWPFNET.Code.OutputInfo;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;


namespace RegExpressWPFNET
{
    /// <summary>
    /// Interaction logic for UCMatches.xaml
    /// </summary>
    partial class UCMatches : UserControl, IDisposable
    {
        readonly UnderliningAdorner LocalUnderliningAdorner;
        readonly UnderliningAdorner ExternalUnderliningAdorner;

        readonly ResumableLoop ShowMatchesLoop;
        readonly ResumableLoop LocalUnderliningLoop;
        readonly ResumableLoop ExternalUnderliningLoop;

        readonly ChangeEventHelper ChangeEventHelper;

        readonly StyleInfo[] HighlightStyleInfos;
        readonly StyleInfo[] HighlightLightStyleInfos;
        readonly StyleInfo MatchNormalStyleInfo;
        readonly StyleInfo MatchValueStyleInfo;
        readonly StyleInfo MatchValueSpecialStyleInfo;
        readonly StyleInfo LocationStyleInfo;
        readonly StyleInfo GroupNameStyleInfo;
        readonly StyleInfo GroupSiblingValueStyleInfo;
        readonly StyleInfo GroupValueStyleInfo;
        readonly StyleInfo GroupFailedStyleInfo;
        readonly StyleInfo GroupOverflowStyleInfo;
        readonly StyleInfo BadLocationStyleInfo;

        bool IsFullyLoaded = false;

        const int MIN_LEFT_WIDTH = 18;

        string? LastText;
        RegexMatches LastMatches = RegexMatches.Empty;
        bool LastShowFirstOnly;
        bool LastShowSucceededGroupsOnly;
        bool LastShowCaptures;
        RegexEngineCapabilityEnum LastEngineCapabilities;
        const RegexEngineCapabilityEnum EngineCapabilitiesUnderInterest = RegexEngineCapabilityEnum.NoGroupIndex | RegexEngineCapabilityEnum.NoGroupSuccessFlag;

        IReadOnlyList<Segment>? LastExternalUnderliningSegments;
        bool LastExternalUnderliningSetSelection;

        readonly List<MatchInfo> MatchInfos = new( );
        int MatchInfosVersion = 0;

        public event EventHandler? SelectionChanged;
        public event EventHandler? Cancelled;
        public event EventHandler? RetryInvoked;


        public UCMatches( )
        {
            InitializeComponent( );

            LocalUnderliningAdorner = new UnderliningAdorner( rtbMatches );
            ExternalUnderliningAdorner = new UnderliningAdorner( rtbMatches );

            ChangeEventHelper = new ChangeEventHelper( rtbMatches );

            HighlightStyleInfos = new[]
            {
                new StyleInfo( "MatchHighlight_0" ),
                new StyleInfo( "MatchHighlight_1" ),
                new StyleInfo( "MatchHighlight_2" )
            };

            HighlightLightStyleInfos = new[]
            {
                new StyleInfo( "MatchHighlight_0_Light" ),
                new StyleInfo( "MatchHighlight_1_Light" ),
                new StyleInfo( "MatchHighlight_2_Light" )
            };

            MatchNormalStyleInfo = new StyleInfo( "MatchNormal" );
            MatchValueStyleInfo = new StyleInfo( "MatchValue" );
            MatchValueSpecialStyleInfo = new StyleInfo( "MatchValueSpecial" );
            LocationStyleInfo = new StyleInfo( "MatchLocation" );
            GroupNameStyleInfo = new StyleInfo( "MatchGroupName" );
            GroupSiblingValueStyleInfo = new StyleInfo( "MatchGroupSiblingValue" );
            GroupValueStyleInfo = new StyleInfo( "MatchGroupValue" );
            GroupFailedStyleInfo = new StyleInfo( "MatchGroupFailed" );
            GroupOverflowStyleInfo = new StyleInfo( "GroupOverflow" );
            BadLocationStyleInfo = new StyleInfo( "BadLocation" );

            secOverflow.Blocks.Remove( paraOverflow );

            ShowMatchesLoop = new ResumableLoop( "ShowMatches", ShowMatchesThreadProc, 333, 555 );
            LocalUnderliningLoop = new ResumableLoop( "Matches Local Underline", LocalUnderliningThreadProc, 222, 444 );
            ExternalUnderliningLoop = new ResumableLoop( "Matches External Underline", ExternalUnderliningThreadProc, 333, 555 );


            pnlDebug.Visibility = Visibility.Collapsed;
#if !DEBUG
            pnlDebug.Visibility = Visibility.Collapsed;
#endif
            //LocalUnderliningAdorner.IsDbgDisabled = true; 
            //ExternalUnderliningAdorner.IsDbgDisabled = true;
        }


        public void Shutdown( )
        {
            StopAll( );
        }


        public void ShowInfo( string text, bool showCancelButton )
        {
            runInfo.Text = text;
            rtbInfo.ScrollToHome( );
            rtbInfo.Visibility = Visibility.Visible;
            btnCancel.Display( showCancelButton );
        }


        private void CancelInfo( )
        {
            rtbInfo.Visibility = Visibility.Hidden;
        }


        public void ShowError( Exception exc, bool scrollToEnd, bool showRetry )
        {
            StopAll( );

            lock( this )
            {
                LastText = null;
                LastMatches = RegexMatches.Empty;
                LastExternalUnderliningSegments = null;
            }

            Dispatcher.BeginInvoke( new Action( ( ) =>
            {
                CancelInfo( );
                ShowOne( rtbError );
                runError.Text = exc.Message.Trim( ) + ( showRetry ? "" : Environment.NewLine );
                if( scrollToEnd )
                {
                    rtbError.ScrollToEnd( );
                }
                else
                {
                    rtbError.ScrollToHome( );
                }
                btnRetry.Display( showRetry );
            } ) );
        }


        public void ShowNoPattern( )
        {
            StopAll( );

            lock( this )
            {
                LastText = null;
                LastMatches = RegexMatches.Empty;
                LastExternalUnderliningSegments = null;
            }

            Dispatcher.BeginInvoke( new Action( ( ) =>
            {
                CancelInfo( );
                ShowOne( rtbNoPattern );
            } ) );
        }


        public void ShowIndeterminateProgress( bool yes )
        {
            pbProgressIndeterminate.Visibility = yes ? Visibility.Visible : Visibility.Hidden;
        }


        public void ShowMatchingInProgress( bool yes )
        {
#if DEBUG
            pnlHourglass.Visibility = yes ? Visibility.Visible : Visibility.Hidden;
#endif
        }


        public void SetMatches( string text, RegexMatches matches, bool showFirstOnly, bool showSucceededGroupsOnly, bool showCaptures, RegexEngineCapabilityEnum engineCapabilities )
        {
            if( matches == null ) throw new ArgumentNullException( nameof( matches ) );

            lock( this )
            {
                if( LastMatches != null )
                {
                    var is_matched_but_no_results = matches.IsMatchedButNoResults;
                    var old_groups = LastMatches.Matches.SelectMany( m => m.Groups ).Select( g => (g.Success, g.Coordinates.NativeIndex, g.Coordinates.NativeLength, g.Value, g.Name) );
                    var new_groups = matches.Matches.SelectMany( m => m.Groups ).Select( g => (g.Success, g.Coordinates.NativeIndex, g.Coordinates.NativeLength, g.Value, g.Name) );

                    var old_captures = LastMatches.Matches.SelectMany( m => m.Groups ).SelectMany( g => g.Captures ).Select( c => c.Value );
                    var new_captures = matches.Matches.SelectMany( m => m.Groups ).SelectMany( g => g.Captures ).Select( c => c.Value );

                    if( rtbMatches.IsVisible &&
                        showFirstOnly == LastShowFirstOnly &&
                        showSucceededGroupsOnly == LastShowSucceededGroupsOnly &&
                        showCaptures == LastShowCaptures &&
                        ( engineCapabilities & EngineCapabilitiesUnderInterest ) == ( LastEngineCapabilities & EngineCapabilitiesUnderInterest ) &&
                        is_matched_but_no_results == LastMatches.IsMatchedButNoResults &&
                        new_groups.SequenceEqual( old_groups ) &&
                        new_captures.SequenceEqual( old_captures ) )
                    {
                        CancelInfo( );

                        LastText = text;
                        LastMatches = matches;
                        LastExternalUnderliningSegments = null;

                        return;
                    }
                }
            }

            ShowMatchesLoop.SignalRewind( );
            LocalUnderliningLoop.SignalRewind( );
            ExternalUnderliningLoop.SignalRewind( );
            LocalUnderliningAdorner.SetRangesToUnderline( null ); //?
            ExternalUnderliningAdorner.SetRangesToUnderline( null ); //?

            lock( this )
            {
                LastText = text;
                LastMatches = matches;
                LastShowCaptures = showCaptures;
                LastShowFirstOnly = showFirstOnly;
                LastShowSucceededGroupsOnly = showSucceededGroupsOnly;
                LastEngineCapabilities = engineCapabilities;
                LastExternalUnderliningSegments = null;
            }

            ShowMatchesLoop.SignalWaitAndExecute( );
            LocalUnderliningLoop.SignalWaitAndExecute( );
            ExternalUnderliningLoop.SignalWaitAndExecute( );
        }


        public void SetExternalUnderlining( IReadOnlyList<Segment>? segments, bool setSelection )
        {
            ExternalUnderliningLoop.SignalRewind( );

            lock( this )
            {
                LastExternalUnderliningSegments = segments;
                LastExternalUnderliningSetSelection = setSelection;
            }

            ExternalUnderliningLoop.SignalWaitAndExecute( );
        }


        public void EnableUnderlining( bool yes )
        {
            LocalUnderliningAdorner.IsOn = yes;
            ExternalUnderliningAdorner.IsOn = yes;

            LocalUnderliningLoop.SignalWaitAndExecute( );
            ExternalUnderliningLoop.SignalWaitAndExecute( );
        }


        public UnderlineInfo GetUnderlinedSegments( )
        {
            RegexMatches matches;

            lock( this )
            {
                matches = LastMatches;
            }

            List<Segment> segments = new( );

            if( !rtbMatches.IsFocused ||
                matches == null ||
                matches.Count == 0 )
            {
                return UnderlineInfo.Empty;
            }

            TextSelection sel = rtbMatches.Selection;

            for( var parent = sel.Start.Parent; parent != null; )
            {
                object? tag = null;

                switch( parent )
                {
                case FrameworkElement fe:
                    tag = fe.Tag;
                    parent = fe.Parent;
                    break;
                case FrameworkContentElement fce:
                    tag = fce.Tag;
                    parent = fce.Parent;
                    break;
                }

                switch( tag )
                {
                case MatchInfo mi:
                    segments.Add( mi.MatchSegment );
                    return new UnderlineInfo( segments );
                case GroupInfo gi:
                    if( !gi.NoGroupIndex ) if( gi.IsSuccess ) segments.Add( gi.GroupSegment );
                    return new UnderlineInfo( segments );
                case CaptureInfo ci:
                    segments.Add( ci.CaptureSegment );
                    return new UnderlineInfo( segments );
                }
            }

            return new UnderlineInfo( segments );
        }


        public void StopAll( )
        {
            ShowMatchesLoop.SignalRewind( );
            LocalUnderliningLoop.SignalRewind( );
            ExternalUnderliningLoop.SignalRewind( );
        }


        private void UserControl_Loaded( object sender, RoutedEventArgs e )
        {
            if( IsFullyLoaded ) return;

            rtbMatches.Document.PageWidth = double.NaN; // (NaN -- wrap)

            var adorner_layer = AdornerLayer.GetAdornerLayer( rtbMatches );
            adorner_layer.Add( LocalUnderliningAdorner );
            adorner_layer.Add( ExternalUnderliningAdorner );

            IsFullyLoaded = true;
        }


        private void BtnCancel_Click( object sender, RoutedEventArgs e )
        {
            Cancelled?.Invoke( this, EventArgs.Empty );
        }


        private void BtnRetry_Click( object sender, RoutedEventArgs e )
        {
            RetryInvoked?.Invoke( this, EventArgs.Empty );
        }


        private void RtbMatches_SelectionChanged( object sender, RoutedEventArgs e )
        {
            if( !IsFullyLoaded ) return;
            if( ChangeEventHelper.IsInChange ) return;
            if( !rtbMatches.IsFocused ) return;

            LocalUnderliningLoop.SignalWaitAndExecute( );

            SelectionChanged?.Invoke( this, EventArgs.Empty );

            ShowDebugInformation( ); // #if DEBUG
        }


        private void RtbMatches_GotFocus( object sender, RoutedEventArgs e )
        {
            LocalUnderliningLoop.SignalWaitAndExecute( );
            ExternalUnderliningLoop.SignalWaitAndExecute( );

            //...?SelectionChanged?.Invoke( this, null );

            if( Properties.Settings.Default.BringCaretIntoView )
            {
                if( rtbMatches.CaretPosition.Parent is FrameworkContentElement p )
                {
                    p.BringIntoView( );
                }
            }
        }


        private void RtbMatches_LostFocus( object sender, RoutedEventArgs e )
        {
            LocalUnderliningLoop.SignalWaitAndExecute( );
        }


        void ShowMatchesThreadProc( ICancellable cnc )
        {
            int match_infos_version = 0;

            lock( MatchInfos )
            {
                MatchInfos.Clear( );
                match_infos_version = ++MatchInfosVersion;
                Dispatcher.BeginInvoke( new Action( ( ) =>
                {
                    ExternalUnderliningLoop.SignalWaitAndExecute( );
                } ) );
            }

            string text = "";
            RegexMatches matches;
            bool show_captures;
            bool show_succeeded_groups_only;
            bool show_first_only;
            RegexEngineCapabilityEnum engine_capabilities;

            lock( this )
            {
                text = LastText ?? "";
                matches = LastMatches;
                show_captures = LastShowCaptures;
                show_succeeded_groups_only = LastShowSucceededGroupsOnly;
                show_first_only = LastShowFirstOnly;
                engine_capabilities = LastEngineCapabilities;
            }

            if( matches.IsMatchedButNoResults )
            {
                Dispatcher.BeginInvoke( new Action( ( ) =>
                {
                    CancelInfo( );
                    ShowOne( rtbIsMatchedButNoResults );
                } ) );

                return;
            }

            if( matches.Count == 0 )
            {
                Dispatcher.BeginInvoke( new Action( ( ) =>
                {
                    CancelInfo( );
                    ShowOne( rtbNoMatches );
                } ) );

                return;
            }

            int MaxMatches = Properties.Settings.Default.MaxMatches < 0 ? int.MaxValue : Properties.Settings.Default.MaxMatches; // <=0?

            int matches_to_show = Math.Min( matches.Count, MaxMatches );
            Typeface? type_face = null;
            double font_size = 0;
            double pixels_per_dip = 0;

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
            {
                pbProgress.Value = 0;
                pbProgress.Maximum = matches_to_show;

                if( secMatches.Blocks.Count > matches_to_show )
                {
                    // remove unneeded paragraphs
                    var r = new TextRange( secMatches.Blocks.ElementAt( matches_to_show ).ElementStart, secMatches.ContentEnd )
                    {
                        Text = ""
                    };
                }

                CancelInfo( );
                ShowOne( rtbMatches );

                if( matches_to_show != matches.Count )
                {
                    // later
                }
                else
                {
                    if( secOverflow.Blocks.Contains( paraOverflow ) )
                    {
                        secOverflow.Blocks.Remove( paraOverflow );
                    }
                }

                type_face = new Typeface( rtbMatches.FontFamily, rtbMatches.FontStyle, rtbMatches.FontWeight, rtbMatches.FontStretch );
                font_size = rtbMatches.FontSize;
                pixels_per_dip = VisualTreeHelper.GetDpi( rtbMatches ).PixelsPerDip;
            } );

            if( cnc.IsCancellationRequested ) return;

            int show_pb_time = unchecked(Environment.TickCount + 333); // (ignore overflow)

            Paragraph? previous_para = null;
            int match_number = -1;
            bool document_has_changed = false;
            double max_text_width = 0;

            int left_width = EvaluateLeftWidth( matches, show_succeeded_groups_only );

            foreach( IMatch match in matches.Matches )
            {
                if( cnc.IsCancellationRequested ) break;

                Debug.Assert( match.Success );

                ++match_number;

                var ordered_groups =
                                    match.Groups
                                        .Skip( 1 ) // skip main group (full match)
                                        .Where( g => !show_succeeded_groups_only || g.Success )
                                        //OrderBy( g => g.Success ? g.Index : match.Index )
                                        .ToList( );

                if( cnc.IsCancellationRequested ) break;

                bool no_group_success_flag = engine_capabilities.HasFlag( RegexEngineCapabilityEnum.NoGroupSuccessFlag );
                bool no_group_index = engine_capabilities.HasFlag( RegexEngineCapabilityEnum.NoGroupIndex );

                int min_text_index = ordered_groups.Select( g => g.Success && !no_group_index ? g.CharIndex : match.CharIndex ).Append( match.CharIndex ).Min( );
                int max_text_index = ordered_groups.Select( g => g.Success && !no_group_index ? g.CharIndex + g.CharLength : match.CharIndex + match.CharLength ).Append( match.CharIndex + match.CharLength ).Max( );
                if( show_captures && !no_group_index )
                {
                    min_text_index = ordered_groups.SelectMany( g => g.Captures ).Select( c => c.CharIndex ).Append( min_text_index ).Min( );
                    max_text_index = ordered_groups.SelectMany( g => g.Captures ).Select( c => c.CharIndex + c.CharLength ).Append( max_text_index ).Max( );
                }

                if( cnc.IsCancellationRequested ) break;

                int MaxMatchLength = Properties.Settings.Default.MaxMatchLength <= 0 ? 500 : Properties.Settings.Default.MaxMatchLength;
                int MaxMatchLeftOutdent = Properties.Settings.Default.MaxMatchLeftOutdent <= 0 ? 50 : Properties.Settings.Default.MaxMatchLeftOutdent;
                int MaxMatchRightOutdent = Properties.Settings.Default.MaxMatchRightOutdent <= 0 ? 50 : Properties.Settings.Default.MaxMatchRightOutdent;

                int left_space_for_match = Math.Min( match.CharIndex - min_text_index, MaxMatchLeftOutdent );
                int right_space_for_match = Math.Min( max_text_index - ( match.CharIndex + Math.Min( match.CharLength, MaxMatchLength ) ), MaxMatchRightOutdent );

                Debug.Assert( left_space_for_match >= 0 );
                Debug.Assert( right_space_for_match >= 0 );

                Paragraph? para = null;
                Run? run = null;
                MatchInfo? match_info = null;
                OutputBuilder match_run_builder = new( MatchValueSpecialStyleInfo );
                bool max_number_achieved = false;

                var highlight_style = HighlightStyleInfos[match_number % HighlightStyleInfos.Length];
                var highlight_light_style = HighlightLightStyleInfos[match_number % HighlightStyleInfos.Length];

                // show match

                string match_name_text = show_first_only ? "Fɪʀꜱᴛ Mᴀᴛᴄʜ" : $"Mᴀᴛᴄʜ {match_number + 1}";
                string plain_text = "";

                ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
                {
                    pbProgress.Value = match_number;
                    if( Environment.TickCount >= show_pb_time )
                    {
                        if( cnc.IsCancellationRequested ) return;
                        pbProgress.Visibility = Visibility.Visible;
                    }

                    if( match_number >= matches_to_show )
                    {
                        max_number_achieved = true;
                    }
                    else
                    {
                        Span span = new( );

                        para = new Paragraph( span );

                        string start_text = match_name_text.PadRight( left_width + left_space_for_match );
                        var start_run = new Run( start_text, span.ContentEnd );
                        start_run.Style( MatchNormalStyleInfo );
                        plain_text += start_text;

                        Inline value_inline;

                        if( match.CharLength == 0 )
                        {
                            value_inline = new Run( "empty", span.ContentEnd ); //
                            value_inline.Style( MatchNormalStyleInfo, LocationStyleInfo );
                        }
                        else
                        {
                            (value_inline, string value_plain_text) = match_run_builder.Build( match.Value, span.ContentEnd, MaxMatchLength + right_space_for_match );
                            value_inline.Style( MatchValueStyleInfo, highlight_style );
                            plain_text += value_plain_text;
                        }

                        string coordinates = $"\x200E  （{match.CharIndex}, {match.CharLength}）";
                        StyleInfo style;

                        if( match.Issue == Coordinates.IssueEnum.BadUtf8Location )
                        {
                            coordinates += $"⚠ Bad UTF-8 location";
                            style = BadLocationStyleInfo;
                        }
                        else
                        {
                            if( match.Value.Length > 0 && ( char.IsLowSurrogate( match.Value.First( ) ) || char.IsHighSurrogate( match.Value.Last( ) ) ) )
                            {
                                coordinates += $"⚠ Partial surrogate";
                            }

                            style = LocationStyleInfo;
                        }
                        run = new Run( coordinates, span.ContentEnd );
                        run.Style( MatchNormalStyleInfo, style );
                        plain_text += coordinates;

                        _ = new LineBreak( span.ElementEnd ); // (after span)

                        match_info = new MatchInfo( matchSegment: new Segment( match.CharIndex, match.CharLength ), span: span, valueInline: value_inline );

                        span.Tag = match_info;

                        lock( MatchInfos )
                        {
                            MatchInfos.Add( match_info );

                            //...ExternalUnderliningEvents.SendRestart( );
                        }

                        // captures for match
                        //if( showCaptures) AppendCaptures( ct, para, LEFT_WIDTH, match, match );
                    }
                } );

                if( max_number_achieved ) break;
                if( cnc.IsCancellationRequested ) break;

                plain_text = "".PadRight( left_width + left_space_for_match + MaxMatchLength + right_space_for_match + 20, 'W' );

                FormattedText ft = new(
                    plain_text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    type_face,
                    font_size, Brushes.Black, pixels_per_dip );
                max_text_width = Math.Max( max_text_width, ft.Width );

                // show groups

                OutputBuilder sibling_run_builder = new( null );

                foreach( var group in ordered_groups )
                {
                    if( cnc.IsCancellationRequested ) break;

                    if( Properties.Settings.Default.MaxGroups >= 0 && match_info!.GroupInfos.Count >= Properties.Settings.Default.MaxGroups )
                    {
                        ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
                        {
                            Run run = new( $"  ⚠ {ordered_groups.Count:#,##0} groups. The rest are not shown." );
                            run.Style( GroupOverflowStyleInfo );
                            para!.Inlines.Add( run );
                            _ = new LineBreak( run.ElementEnd );
                        } );

                        break;
                    }

                    int left_space_for_group;
                    bool too_far_to_left = false;
                    bool too_far_to_right = false;

                    if( !group.Success || no_group_index || group.ValueOnly )
                    {
                        left_space_for_group = left_space_for_match;
                    }
                    else
                    {
                        if( group.CharIndex > match.CharIndex && group.CharIndex < match.CharIndex + match.CharLength )
                        {
                            left_space_for_group = left_space_for_match + ( group.CharIndex - match.CharIndex );

                            int right_excess = ( left_space_for_group + group.CharLength ) - ( left_space_for_match + MaxMatchLength + MaxMatchRightOutdent );

                            if( right_excess > 0 )
                            {
                                left_space_for_group -= right_excess;
                                if( left_space_for_group < 0 )
                                {
                                    left_space_for_group = 0;
                                    too_far_to_left = true;
                                }
                                too_far_to_right = true;
                            }
                        }
                        else
                        {
                            left_space_for_group = left_space_for_match + ( group.CharIndex - match.CharIndex );

                            if( left_space_for_group < 0 )
                            {
                                left_space_for_group = 0;
                                too_far_to_left = true;
                            }
                            else
                            {
                                int right_excess = ( left_space_for_group + group.CharLength ) - ( left_space_for_match + MaxMatchLength + MaxMatchRightOutdent );

                                if( right_excess > 0 )
                                {
                                    left_space_for_group -= right_excess;
                                    if( left_space_for_group < 0 )
                                    {
                                        left_space_for_group = 0;
                                        too_far_to_left = true;
                                    }
                                    too_far_to_right = true;
                                }
                            }
                        }
                    }

                    Debug.Assert( left_space_for_group >= 0 );

                    string group_name_text = $" • Gʀᴏᴜᴘ ‹{group.Name}›";

                    ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
                    {
                        var span = new Span( );

                        var start_run = new Run( group_name_text.PadRight( left_width ), span.ContentEnd );
                        start_run.Style( GroupNameStyleInfo );

                        // (NOTE. Overlaps of groups are possible in this example: (?=(..))

                        Inline value_inline;
                        Inline inl;

                        if( !group.Success )
                        {
                            if( no_group_success_flag )
                            {
                                value_inline = new Run( "empty or failed", span.ContentEnd );
                                value_inline.Style( LocationStyleInfo );
                            }
                            else
                            {
                                value_inline = new Run( "failed", span.ContentEnd );
                                value_inline.Style( GroupFailedStyleInfo );
                            }
                        }
                        else if( group.CharLength == 0 )
                        {
                            if( no_group_success_flag )
                            {
                                value_inline = new Run( "empty or failed", span.ContentEnd );
                                value_inline.Style( LocationStyleInfo );
                            }
                            else
                            {
                                value_inline = new Run( "empty", span.ContentEnd );
                                value_inline.Style( LocationStyleInfo );
                            }
                        }
                        else
                        {
                            string left;
                            string middle;
                            string right;

                            if( no_group_index || group.ValueOnly )
                            {
                                left = "";
                                middle = group.Value;
                                right = "";
                            }
                            else
                            {
                                if( too_far_to_left || too_far_to_right )
                                {
                                    left = "".PadRight( left_space_for_group );
                                    middle = group.Value;
                                    right = "";
                                }
                                else
                                {
                                    left = Utilities.SubstringFromTo( text, match.CharIndex, group.CharIndex );
                                    middle = group.Value;
                                    right = Utilities.SubstringFromTo( text, group.CharIndex + group.CharLength, Math.Max( match.CharIndex + match.CharLength, group.CharIndex + group.CharLength ) );

                                    left = left.PadLeft( left_space_for_group );
                                }
                            }

                            if( left.Length > 0 )
                            {
                                (inl, _) = sibling_run_builder.Build( left, span.ContentEnd );
                                inl.Style( GroupSiblingValueStyleInfo );
                            }

                            (value_inline, _) = match_run_builder.Build( middle, span.ContentEnd, left_space_for_match + MaxMatchLength + MaxMatchRightOutdent - left.Length );
                            value_inline.Style( GroupValueStyleInfo, highlight_light_style );

                            if( right.Length > 0 )
                            {
                                (inl, _) = sibling_run_builder.Build( right, span.ContentEnd, left_space_for_match + MaxMatchLength + MaxMatchRightOutdent - ( left.Length + middle.Length ) );
                                inl.Style( GroupSiblingValueStyleInfo );
                            }
                        }

                        if( cnc.IsCancellationRequested ) return;

                        if( group.Success )
                        {
                            if( !no_group_index && !group.ValueOnly )
                            {
                                string coordinates = $"\x200E  （{group.CharIndex}, {group.CharLength}）";
                                StyleInfo style;

                                if( group.Issue == Coordinates.IssueEnum.BadUtf8Location )
                                {
                                    coordinates += $"⚠ Bad UTF-8 location";
                                    style = BadLocationStyleInfo;
                                }
                                else
                                {
                                    if( group.Value.Length > 0 && ( char.IsLowSurrogate( group.Value.First( ) ) || char.IsHighSurrogate( group.Value.Last( ) ) ) )
                                    {
                                        coordinates += $"⚠ Partial surrogate";
                                    }

                                    style = LocationStyleInfo;
                                }

                                run = new Run( coordinates, span.ContentEnd );
                                run.Style( MatchNormalStyleInfo, style );
                            }
                        }

                        para!.Inlines.Add( span );
                        _ = new LineBreak( span.ElementEnd ); // (after span)

                        var group_info = new GroupInfo( parent: match_info!, isSuccess: group.Success, groupSegment: new Segment( group.CharIndex, group.CharLength ), span: span, valueInline: value_inline,
                            noGroupIndex: no_group_index || group.ValueOnly, noGroupSuccessFlag: no_group_success_flag );

                        span.Tag = group_info;

                        match_info!.GroupInfos.Add( group_info );

                        // captures

                        if( show_captures && !no_group_index && !group.ValueOnly )
                        {
                            AppendCaptures( cnc, group_info, para, left_width, left_space_for_match,
                                MaxMatchLeftOutdent, MaxMatchLength, MaxMatchRightOutdent,
                                text, match, group, highlight_light_style, match_run_builder, sibling_run_builder );
                        }
                    } );
                }

                if( cnc.IsCancellationRequested ) break;

                ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
                {
                    // adjust the horizontal scrollbar (increase only); will be also set at the end
                    if( max_text_width > 0 )
                    {
                        if( rtbMatches.Document.PageWidth == double.NaN || rtbMatches.Document.PageWidth < max_text_width ) rtbMatches.Document.PageWidth = max_text_width;
                    }

                    if( previous_para == null )
                    {
                        var first_block = secMatches.Blocks.FirstBlock;
                        if( first_block == null )
                        {
                            secMatches.Blocks.Add( para );
                        }
                        else
                        {
                            secMatches.Blocks.InsertBefore( first_block, para );
                            secMatches.Blocks.Remove( first_block );
                        }
                    }
                    else
                    {
                        if( !previous_para.ContentStart.IsInSameDocument( rtbMatches.Document.ContentStart ) )
                        {
                            document_has_changed = true;
                        }
                        else
                        {
                            var next = previous_para.NextBlock;
                            if( next != null ) secMatches.Blocks.Remove( next );

                            secMatches.Blocks.InsertAfter( previous_para, para );
                        }
                    }
                } );

                if( document_has_changed ) break;

                previous_para = para;
            } // (foreach match)

            if( document_has_changed ) return;

            if( cnc.IsCancellationRequested ) return;

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
            {
                // adjust horizontal scrollbar
                if( rtbMatches.ViewportWidth > max_text_width )
                {
                    rtbMatches.Document.PageWidth = double.NaN;
                }
                else
                {
                    rtbMatches.Document.PageWidth = max_text_width;
                }

                pbProgress.Visibility = Visibility.Hidden;

                if( matches_to_show != matches.Count )
                {
                    if( !secOverflow.Blocks.Contains( paraOverflow ) )
                    {
                        secOverflow.Blocks.Add( paraOverflow );
                    }
                }
            } );

            Dispatcher.BeginInvoke( new Action( ( ) =>
            {
                ExternalUnderliningLoop.SignalWaitAndExecute( );
            } ) );
        }

        void AppendCaptures( ICancellable cnc, GroupInfo groupInfo, Paragraph para, int leftWidth, int leftSpaceForMatch,
            int MaxMatchLeftOutdent, int MaxMatchLength, int MaxMatchRightOutdent,
            string text, IMatch match, IGroup group, StyleInfo highlightStyle,
            OutputBuilder runBuilder, OutputBuilder siblingRunBuilder )
        {
            int capture_number = -1;
            foreach( ICapture capture in group.Captures )
            {
                if( cnc.IsCancellationRequested ) break;

                if( Properties.Settings.Default.MaxCaptures >= 0 && groupInfo.CaptureInfos.Count >= Properties.Settings.Default.MaxCaptures )
                {
                    Run run = new( $"      ⚠ {group.Captures.Count( ):#,##0} captures. The rest are not shown." );
                    run.Style( GroupOverflowStyleInfo );
                    para.Inlines.Add( run );
                    _ = new LineBreak( run.ElementEnd );

                    break;
                }

                ++capture_number;

                int left_space_for_capture;
                bool too_far_to_left = false;
                bool too_far_to_right = false;

                if( capture.CharIndex > match.CharIndex && capture.CharIndex < match.CharIndex + match.CharLength )
                {
                    left_space_for_capture = leftSpaceForMatch + ( capture.CharIndex - match.CharIndex );

                    int right_excess = ( left_space_for_capture + capture.CharLength ) - ( leftSpaceForMatch + MaxMatchLength + MaxMatchRightOutdent );

                    if( right_excess > 0 )
                    {
                        left_space_for_capture -= right_excess;
                        if( left_space_for_capture < 0 )
                        {
                            left_space_for_capture = 0;
                            too_far_to_left = true;
                        }
                        too_far_to_right = true;
                    }
                }
                else
                {
                    left_space_for_capture = leftSpaceForMatch + ( capture.CharIndex - match.CharIndex );

                    if( left_space_for_capture < 0 )
                    {
                        left_space_for_capture = 0;
                        too_far_to_left = true;
                    }
                    else
                    {
                        int right_excess = ( left_space_for_capture + capture.CharLength ) - ( leftSpaceForMatch + MaxMatchLength + MaxMatchRightOutdent );

                        if( right_excess > 0 )
                        {
                            left_space_for_capture -= right_excess;
                            if( left_space_for_capture < 0 )
                            {
                                left_space_for_capture = 0;
                                too_far_to_left = true;
                            }
                            too_far_to_right = true;
                        }
                    }
                }

                Debug.Assert( left_space_for_capture >= 0 );

                string capture_name_text = $"  ◦ Cᴀᴘᴛᴜʀᴇ {capture_number}";

                var span = new Span( );

                var start_run = new Run( capture_name_text.PadRight( leftWidth ), span.ContentEnd );
                start_run.Style( GroupNameStyleInfo );

                Inline value_inline;
                Inline inline;

                if( capture.CharLength == 0 )
                {
                    value_inline = new Run( "empty", span.ContentEnd );
                    value_inline.Style( MatchNormalStyleInfo, LocationStyleInfo );
                }
                else
                {
                    string left;
                    string middle;
                    string right;

                    if( too_far_to_left || too_far_to_right )
                    {
                        left = "".PadRight( left_space_for_capture );
                        middle = capture.Value;
                        right = "";
                    }
                    else
                    {
                        left = Utilities.SubstringFromTo( text, match.CharIndex, capture.CharIndex );
                        middle = capture.Value;
                        right = Utilities.SubstringFromTo( text, capture.CharIndex + capture.CharLength, Math.Max( match.CharIndex + match.CharLength, capture.CharIndex + capture.CharLength ) );

                        left = left.PadLeft( left_space_for_capture );
                    }

                    if( left.Length > 0 )
                    {
                        (inline, _) = siblingRunBuilder.Build( left, span.ContentEnd );
                        inline.Style( GroupSiblingValueStyleInfo );
                    }

                    (value_inline, _) = runBuilder.Build( middle, span.ContentEnd, leftSpaceForMatch + MaxMatchLength + MaxMatchRightOutdent - left.Length );
                    value_inline.Style( GroupValueStyleInfo, highlightStyle );

                    if( right.Length > 0 )
                    {
                        (inline, _) = siblingRunBuilder.Build( right, span.ContentEnd, leftSpaceForMatch + MaxMatchLength + MaxMatchRightOutdent - ( left.Length + middle.Length ) );
                        inline.Style( GroupSiblingValueStyleInfo );
                    }
                }

                string coordinates = $"\x200E  （{capture.CharIndex}, {capture.CharLength}）";
                StyleInfo style;

                if( capture.Issue == Coordinates.IssueEnum.BadUtf8Location )
                {
                    coordinates += $"⚠ Bad UTF-8 location";
                    style = BadLocationStyleInfo;
                }
                else
                {
                    if( capture.Value.Length > 0 && ( char.IsLowSurrogate( capture.Value.First( ) ) || char.IsHighSurrogate( capture.Value.Last( ) ) ) )
                    {
                        coordinates += $"⚠ Partial surrogate";
                    }

                    style = LocationStyleInfo;
                }

                inline = new Run( coordinates, span.ContentEnd );
                inline.Style( MatchNormalStyleInfo, style );

                para.Inlines.Add( span );
                _ = new LineBreak( span.ElementEnd ); // (after span)

                var capture_info = new CaptureInfo( groupInfo, new Segment( capture.CharIndex, capture.CharLength ), span, value_inline );

                span.Tag = capture_info;

                groupInfo.CaptureInfos.Add( capture_info );
            }
        }


        List<Info> GetUnderliningInfos( ICancellable cnc )
        {
            List<Info> infos = new( );

            TextSelection sel = rtbMatches.Selection;

            for( var parent = sel.Start.Parent; parent != null; )
            {
                if( cnc.IsCancellationRequested ) return infos;

                object? tag = null;

                switch( parent )
                {
                case FrameworkElement fe:
                    tag = fe.Tag;
                    parent = fe.Parent;
                    break;
                case FrameworkContentElement fce:
                    tag = fce.Tag;
                    parent = fce.Parent;
                    break;
                }

                switch( tag )
                {
                case MatchInfo mi:
                    infos.Add( mi );
                    return infos;
                case GroupInfo gi:
                    if( !gi.NoGroupIndex ) infos.Add( gi );
                    return infos;
                case CaptureInfo ci:
                    infos.Add( ci );
                    return infos;
                }
            }

            return infos;
        }


        void LocalUnderliningThreadProc( ICancellable cnc )
        {
            List<Info>? infos = null;
            bool is_focused = true;

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
            {
                infos = GetUnderliningInfos( cnc );
                is_focused = rtbMatches.IsFocused;
            } );

            if( cnc.IsCancellationRequested ) return;

            var inlines_to_underline = new List<Inline>( );

            if( is_focused )
            {
                foreach( var info in infos! )
                {
                    if( cnc.IsCancellationRequested ) break;

                    switch( info )
                    {
                    case MatchInfo mi:
                        inlines_to_underline.Add( mi.ValueInline );
                        break;
                    case GroupInfo gi:
                        if( gi.IsSuccess && !gi.NoGroupIndex ) inlines_to_underline.Add( gi.ValueInline );
                        break;
                    case CaptureInfo ci:
                        inlines_to_underline.Add( ci.ValueInline );
                        break;
                    }
                }
            }

            if( cnc.IsCancellationRequested ) return;

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
                        {
                            LocalUnderliningAdorner.SetRangesToUnderline(
                                inlines_to_underline
                                    .Select( i => (i.ContentStart, i.ContentEnd) )
                                    .ToList( ) );
                        } );
        }


        void ExternalUnderliningThreadProc( ICancellable cnc )
        {
            IReadOnlyList<Segment>? segments0;
            bool set_selection;
            RegexEngineCapabilityEnum engine_capabilities;

            lock( this )
            {
                segments0 = LastExternalUnderliningSegments;
                set_selection = LastExternalUnderliningSetSelection;
                engine_capabilities = LastEngineCapabilities;
            }

            var inlines_to_underline = new List<(Inline inline, Info info)>( );

            if( segments0 != null )
            {
                var segments = new HashSet<Segment>( segments0 );

                int match_infos_version;

                lock( MatchInfos )
                {
                    match_infos_version = MatchInfosVersion;
                }

                for( int i_m = 0; ; i_m++ )
                {
                    MatchInfo? mi = null;

                    lock( MatchInfos )
                    {
                        if( match_infos_version == MatchInfosVersion && i_m < MatchInfos.Count ) mi = MatchInfos[i_m];
                    }

                    if( mi == null ) break;

                    bool no_group_index = engine_capabilities.HasFlag( RegexEngineCapabilityEnum.NoGroupIndex );

                    if( !no_group_index )
                    {
                        for( int i_g = 0; ; i_g++ )
                        {
                            if( cnc.IsCancellationRequested ) break;

                            GroupInfo? gi = null;

                            lock( MatchInfos )
                            {
                                if( match_infos_version == MatchInfosVersion && i_g < mi.GroupInfos.Count ) gi = mi.GroupInfos[i_g];
                            }

                            if( gi == null ) break;
                            if( gi.NoGroupIndex ) continue;

                            if( segments.Contains( gi.GroupSegment ) )
                            {
                                inlines_to_underline.Add( (gi.ValueInline, gi) );
                            }

                            for( int i_c = 0; ; i_c++ )
                            {
                                if( cnc.IsCancellationRequested ) break;

                                CaptureInfo? ci = null;

                                lock( MatchInfos )
                                {
                                    if( match_infos_version == MatchInfosVersion && i_c < gi.CaptureInfos.Count ) ci = gi.CaptureInfos[i_c];
                                }

                                if( ci == null ) break;

                                if( segments.Contains( ci.CaptureSegment ) )
                                {
                                    inlines_to_underline.Add( (ci.ValueInline, ci) );
                                }
                            }
                        }
                    }

                    if( segments.Contains( mi.MatchSegment ) )
                    {
                        inlines_to_underline.Add( (mi.ValueInline, mi) );
                    }
                }

                if( cnc.IsCancellationRequested ) return;
            }

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
            {
                ExternalUnderliningAdorner.SetRangesToUnderline(
                    inlines_to_underline
                        .Select( r => (r.inline.ContentStart, r.inline.ContentEnd) )
                        .ToList( ) );

                /*
				 * Does not work well with another 'ScrollIntoView' that appears bellow
				var first_span = inlines_to_underline.FirstOrDefault( ).info?.GetMatchInfo( ).Span;

				if( first_span != null )
				{
					var rect = Rect.Union(
						first_span.ContentStart.GetCharacterRect( LogicalDirection.Forward ),
						first_span.ContentEnd.GetCharacterRect( LogicalDirection.Backward ) );

					RtbUtilities.ScrollIntoView( rtbMatches, rect, isRelativeRect: true );
				}
				*/
            } );

            if( cnc.IsCancellationRequested ) return;

            ChangeEventHelper.Invoke( CancellationToken.None, ( ) =>
            {
                var first_inline = inlines_to_underline.FirstOrDefault( ).inline;
                var last_inline = inlines_to_underline.LastOrDefault( ).inline;

                if( first_inline != null )
                {
                    Debug.Assert( last_inline != null );

                    RtbUtilities.BringIntoViewInvoked( cnc, rtbMatches,
                        first_inline.ContentStart, last_inline.ContentEnd, fullHorizontalScrollIfInvisible: true );
                }

                if( set_selection && !rtbMatches.IsKeyboardFocused )
                {
                    if( first_inline != null )
                    {
                        var p = first_inline.ContentStart.GetInsertionPosition( LogicalDirection.Forward );
                        rtbMatches.Selection.Select( p, p );
                    }
                }
            } );
        }


        void ShowOne( RichTextBox rtb )
        {
            void setVisibility( RichTextBox rtb1 )
            {
                var v = rtb1 == rtb ? Visibility.Visible : Visibility.Hidden;
                rtb1.Visibility = v;
            }

            setVisibility( rtbMatches );
            setVisibility( rtbNoMatches );
            setVisibility( rtbNoPattern );
            setVisibility( rtbError );
            setVisibility( rtbIsMatchedButNoResults );

            if( !rtbMatches.IsVisible )
            {
                ChangeEventHelper.Do( ( ) =>
                {
                    secMatches.Blocks.Clear( );
                } );
            }

            if( !rtbError.IsVisible )
            {
                runError.Text = "";
            }

            pbProgress.Visibility = Visibility.Hidden;
            ShowIndeterminateProgress( false );
        }


        static int EvaluateLeftWidth( RegexMatches matches, bool showSucceededGroupsOnly )
        {
            if( matches == null ) return MIN_LEFT_WIDTH;

            int max_name_length = matches.Matches
                .SelectMany( m => m.Groups )
                .Where( g => !showSucceededGroupsOnly || g.Success )
                .Select( m => m.Name.Length )
                .Append( 0 )
                .Max( );

            int w = max_name_length + 11;

            if( w < MIN_LEFT_WIDTH ) return MIN_LEFT_WIDTH;

            return MIN_LEFT_WIDTH + ( ( w - MIN_LEFT_WIDTH ) / 4 + 1 ) * 4;
        }


        [Conditional( "DEBUG" )]
        private void ShowDebugInformation( )
        {
            string s = "";

            TextPointer start = rtbMatches.Selection.Start;

            Rect rectB = start.GetCharacterRect( LogicalDirection.Backward );
            Rect rectF = start.GetCharacterRect( LogicalDirection.Forward );

            s += $"BPos: {(int)rectB.Left}×{(int)rectB.Bottom}, FPos: {(int)rectF.Left}×{(int)rectF.Bottom}";

            char[] bc = new char[1];
            char[] fc = new char[1];

            int bn = start.GetTextInRun( LogicalDirection.Backward, bc, 0, 1 );
            int fn = start.GetTextInRun( LogicalDirection.Forward, fc, 0, 1 );

            s += $", Bc: '{( bn == 0 ? '∅' : bc[0] )}', Fc: '{( fn == 0 ? '∅' : fc[0] )}";

            lblDbgInfo.Content = s;
        }


        private void BtnDbgSave_Click( object sender, RoutedEventArgs e )
        {
#if DEBUG
            rtbMatches.Focus( );

            Utilities.DbgSaveXAML( @"debug-ucmatches.xml", rtbMatches.Document );

            //SaveToPng( Window.GetWindow( this ), "debug-ucmatches.png" );
#endif
        }


        private void BtnDbgLoad_Click( object sender, RoutedEventArgs e )
        {
#if DEBUG
            rtbMatches.Focus( );

            Utilities.DbgLoadXAML( rtbMatches.Document, @"debug-ucmatches.xml" );
#endif
        }


        #region IDisposable Support

        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose( bool disposing )
        {
            if( !disposedValue )
            {
                if( disposing )
                {
                    // TODO: dispose managed state (managed objects).

                    using( ShowMatchesLoop ) { }
                    using( LocalUnderliningLoop ) { }
                    using( ExternalUnderliningLoop ) { }
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                disposedValue = true;
            }
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~UCMatches()
        // {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        // This code added to correctly implement the disposable pattern.
        public void Dispose( )
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose( true );
            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }

        #endregion IDisposable Support

    }
}
