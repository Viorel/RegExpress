using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace RustPlugin;

sealed class Rootobject
{
    public string?[]? names { get; set; } // (not in 'rexile')
    public required int[][] matches { get; set; }
}

internal static class CommonUtilities1
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        Utf8IndexConverter index_converter = new( text );
        SimpleTextGetter? stg = new( text );

        foreach( int[] m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.Length < 2 || ( m.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.Length}." );

            // match and main group

            SimpleMatch match;

            {
                int native_start = m[0];
                int native_end = m[1];

                Debug.Assert( native_start >= 0 && native_end >= native_start );

                match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.Length; i += 2 )
            {
                int group_index = i / 2;

                int native_start = m[i];
                int native_end = m[i + 1];

                string? name = rootObject.names?[group_index];
                if( string.IsNullOrWhiteSpace( name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                bool success = native_start >= 0 && native_end >= 0;

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
