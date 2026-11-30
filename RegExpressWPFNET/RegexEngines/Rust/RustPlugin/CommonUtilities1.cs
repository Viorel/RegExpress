using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace RustPlugin;

sealed class Rootobject
{
    public string?[]? names { get; set; } // (not in 'rexile')
    public required int[][] matches { get; set; }
}

internal static class CommonUtilities1
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );
        SimpleTextGetter? stg = new( text );

        foreach( int[] m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.Length < 2 || ( m.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.Length}." );

            // match and main group

            SimpleMatch match;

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

                int native0 = m[i];
                int native1 = m[i + 1];

                string? name = rootObject.names?[group_index];
                if( string.IsNullOrWhiteSpace( name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                bool success = native0 >= 0 && native1 >= 0;

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
