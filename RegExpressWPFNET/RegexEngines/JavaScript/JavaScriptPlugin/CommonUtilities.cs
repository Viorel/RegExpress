using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

namespace JavaScriptPlugin;

internal class OutputMatch
{
    [JsonPropertyName( "i" )]
    public required int[]?[] UnnamedGroups { get; set; }

    [JsonPropertyName( "g" )]
    public IReadOnlyDictionary<string, int[]>? NamedGroups { get; set; }
}

internal static class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, OutputMatch[]? outputMatches, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind, bool orderNamedGroups = false )
    {
        if( outputMatches == null || outputMatches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( OutputMatch native_match in outputMatches )
        {
            if( cnc.IsCancellationRequested ) break;

            SimpleMatch match;

            {
                // match and default group

                int[] g = native_match.UnnamedGroups[0]!;
                Debug.Assert( g != null && g.Length == 2 );

                int native0 = g[0];
                int native1 = g[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            {
                // other groups (including named groups)

                for( int group_index = 1; group_index < native_match.UnnamedGroups.Length; group_index++ )
                {
                    string name = group_index.ToString( CultureInfo.InvariantCulture );

                    int[]? g = native_match.UnnamedGroups[group_index];
                    Debug.Assert( g == null || g.Length == 0 || g.Length == 2 );

                    if( g == null || g.Length == 0 || g[0] < 0 || g[1] < 0 )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        int native0 = g[0];
                        int native1 = g[1];

                        match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                    }
                }
            }

            {
                // named groups

                if( native_match.NamedGroups != null )
                {
                    IEnumerable<KeyValuePair<string, int[]>> pairs =
                        orderNamedGroups ?
                        native_match.NamedGroups.OrderBy( p => p.Value == null || p.Value.Length < 2 || p.Value[0] < 0 || p.Value[1] < 0 ? int.MaxValue : p.Value[0] ) :
                        native_match.NamedGroups;
                    ;

                    foreach( KeyValuePair<string, int[]> kvp in pairs )
                    {
                        string name = kvp.Key;
                        int[]? g = kvp.Value;
                        Debug.Assert( g == null || g.Length == 0 || g.Length == 2 );

                        if( g == null || g.Length == 0 || g[0] < 0 || g[1] < 0 ) // (failed named groups are not actually included)
                        {
                            match.AddFailedGroup( name );
                        }
                        else
                        {
                            int native0 = g[0];
                            int native1 = g[1];

                            match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                        }
                    }
                }

                matches.Add( match );
            }
        }

        return new RegexMatches( matches.Count, matches );
    }
}
