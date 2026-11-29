using System.Buffers;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LokadUtf8RegexWorker
{
    internal class Program
    {
        sealed class InputArgs
        {
            public required string pattern { get; set; }
            public required string text { get; set; }
            public Options? options { get; set; }
        }

        sealed class Options
        {
            public bool Compiled { get; set; }
            public bool CultureInvariant { get; set; }
            public bool ECMAScript { get; set; }
            public bool ExplicitCapture { get; set; }
            public bool IgnoreCase { get; set; }
            public bool IgnorePatternWhitespace { get; set; }
            public bool Multiline { get; set; }
            public bool NonBacktracking { get; set; }
            public bool RightToLeft { get; set; }
            public bool Singleline { get; set; }

            public long? Timeout { get; set; }
        }

        public sealed class Output
        {
            public required List<string> Names { get; init; }
            public required List<List<List<int>>> Matches { get; init; }
        }

        static void Main( string[] args )
        {
            try
            {
                Console.InputEncoding = Encoding.UTF8;
                Console.OutputEncoding = Encoding.UTF8;

                string input_string = Console.In.ReadToEnd( );

                InputArgs input_args = JsonSerializer.Deserialize<InputArgs>( input_string )!;

                string pattern = input_args.pattern;
                string text = input_args.text;

                System.Text.RegularExpressions.RegexOptions options = System.Text.RegularExpressions.RegexOptions.None;

                if( input_args.options != null )
                {
                    if( input_args.options.Compiled ) options |= System.Text.RegularExpressions.RegexOptions.Compiled;
                    if( input_args.options.CultureInvariant ) options |= System.Text.RegularExpressions.RegexOptions.CultureInvariant;
                    if( input_args.options.ECMAScript ) options |= System.Text.RegularExpressions.RegexOptions.ECMAScript;
                    if( input_args.options.ExplicitCapture ) options |= System.Text.RegularExpressions.RegexOptions.ExplicitCapture;
                    if( input_args.options.IgnoreCase ) options |= System.Text.RegularExpressions.RegexOptions.IgnoreCase;
                    if( input_args.options.IgnorePatternWhitespace ) options |= System.Text.RegularExpressions.RegexOptions.IgnorePatternWhitespace;
                    if( input_args.options.Multiline ) options |= System.Text.RegularExpressions.RegexOptions.Multiline;
                    if( input_args.options.NonBacktracking ) options |= System.Text.RegularExpressions.RegexOptions.NonBacktracking;
                    if( input_args.options.RightToLeft ) options |= System.Text.RegularExpressions.RegexOptions.RightToLeft;
                    if( input_args.options.Singleline ) options |= System.Text.RegularExpressions.RegexOptions.Singleline;
                }

                TimeSpan timeout = input_args.options?.Timeout == null ? System.Text.RegularExpressions.Regex.InfiniteMatchTimeout : TimeSpan.FromMilliseconds( input_args.options.Timeout.Value );

                byte[] text_bytes = Encoding.UTF8.GetBytes( text );

                Lokad.Utf8Regex.Utf8RegexPolicy policy = new( )
                {
                    MatchTimeout = timeout,
                };

                Lokad.Utf8Regex.Utf8Regex regex = new( pattern, options, policy );

                List<List<List<int>>> matches = [];

                Lokad.Utf8Regex.Utf8RegexMatchCursor match_cursor = regex.CreateMatchCursor( text_bytes );

                while( match_cursor.MoveNext( out Lokad.Utf8Regex.Utf8RangeMatch match ) )
                {
                    if( !match.Success ) break;

                    List<List<int>> groups = [[match.Value.StartOffsetInBytes, match.Value.EndOffsetInBytes]];

                    for( int i = 1; i <= regex.CaptureGroupCount; ++i )
                    {
                        List<int> captures = [];

                        if( !match.TryGetGroup( i, out Lokad.Utf8Regex.Utf8CaptureRange gr ) || !gr.Success )
                        {
                            // nothing added
                        }
                        else
                        {
                            Debug.Assert( gr.Success );

                            captures.Add( gr.StartOffsetInBytes );
                            captures.Add( gr.EndOffsetInBytes );

                            ReadOnlySpan<Lokad.Utf8Regex.Utf8CaptureRange> capture_ranges = match.GetCaptures( i );

                            foreach( Lokad.Utf8Regex.Utf8CaptureRange capture_range in capture_ranges )
                            {
                                Debug.Assert( capture_range.Success );

                                captures.Add( capture_range.StartOffsetInBytes );
                                captures.Add( capture_range.EndOffsetInBytes );
                            }
                        }

                        groups.Add( captures );
                    }

                    matches.Add( groups );
                }

                List<string> names = [];

                for( int i = 0; i <= regex.CaptureGroupCount; ++i )
                {
                    byte[] buffer = [8];

                    OperationStatus status = regex.TryCopyGroupNameUtf8( i, buffer.AsSpan( ), out int bytes_required );

                    switch( status )
                    {
                    case OperationStatus.Done:
                        names.Add( Encoding.UTF8.GetString( buffer[0..bytes_required] ) );
                        break;
                    case OperationStatus.DestinationTooSmall:
                        buffer = new byte[bytes_required];
                        status = regex.TryCopyGroupNameUtf8( i, buffer.AsSpan( ), out int _ );
                        if( status != OperationStatus.Done ) throw new InvalidOperationException( "Failed to get group name" );
                        names.Add( Encoding.UTF8.GetString( buffer[0..bytes_required] ) );
                        break;
                    default:
                        throw new InvalidOperationException( "Failed to get group name" );
                    }
                }

                Output output = new( )
                {
                    Names = names,
                    Matches = matches
                };
                string json = JsonSerializer.Serialize( output );

                Console.Out.WriteLine( json );
            }
            catch( Exception exc )
            {
                Console.Error.WriteLine( $"{exc.GetType( ).Name}: {exc.Message}" );
            }
        }
    }
}
