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
    public string[]? Names { get; set; } // (not in 'tre'; can be incomplete it 'go-ecma-regexp')
    public required int[][]? Matches { get; set; }
}

internal static class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.Matches == null || rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( int[] m in rootObject.Matches )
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

                string? name = group_index < rootObject.Names?.Length ? rootObject.Names[group_index] : null; // (for unnamed groups, 'regexp2' returns numbers)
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
