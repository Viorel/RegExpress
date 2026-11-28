using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace GoPlugin;

internal sealed class Rootobject
{
    public string[]? Names { get; set; } // (not in 'tre')
    public required int[][]? Matches { get; set; }
}

internal static class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject, bool isCodepoint )
    {
        if( rootObject.Matches == null || rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = isCodepoint ? new CodepointIndexConverter( text ) : new Utf8IndexConverter( text );

        foreach( int[] m in rootObject.Matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.Length < 2 || ( m.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.Length}." );

            SimpleMatch match;

            // match and main group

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

                string? name = rootObject.Names?[group_index]; // (for unnamed groups, 'regexp2' returns numbers)
                if( string.IsNullOrWhiteSpace( name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                bool success = m[i] >= 0 && m[i + 1] >= 0;

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    int native_start = m[i];
                    int native_end = m[i + 1];

                    Debug.Assert( native_start >= 0 && native_end >= native_start );

                    match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
