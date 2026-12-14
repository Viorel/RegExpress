using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace JavaPlugin;

internal sealed class Rootobject2
{
    public required string?[] names { get; set; }
    public required int[][] matches { get; set; }
}

internal static class CommonUtilities2
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject2 rootObject, bool tryNames, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( int[] m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.Length < 2 || ( m.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.Length}." );

            SimpleMatch match;

            // match and main group

            {
                int native0 = m[0];
                int native1 = m[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.Length; i += 2 )
            {
                int group_index = i / 2;

                string? name = group_index < rootObject.names.Length ? rootObject.names[group_index] : null;
                if( string.IsNullOrWhiteSpace( name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                bool success = m[i] >= 0 && m[i + 1] >= 0;

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    int native0 = m[i];
                    int native1 = m[i + 1];

                    match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
