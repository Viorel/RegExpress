using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;


namespace DotNETPlugin;

sealed class Rootobject1
{
    public required string[] Names { get; init; }
    public required int[][][] Matches { get; init; }
}

static class CommonUtilities1
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject1 rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<SimpleMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( int[][] m in rootObject.Matches )
        {
            if( cnc.IsCancellationRequested ) break;

            // match and default group

            SimpleMatch match;

            {
                int native0 = m[0][0];
                int native1 = m[0][1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            // other groups and captures

            for( int group_index = 1; group_index < m.Length; group_index++ )
            {
                string? name = group_index >= rootObject.Names.Length ? null : rootObject.Names[group_index];
                if( string.IsNullOrWhiteSpace( name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                int[] captures = m[group_index];

                if( captures.Length == 0 ) // failed
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    SimpleGroup group;

                    {
                        // group

                        int native0 = captures[0];
                        int native1 = captures[1];

                        group = match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                    }

                    {
                        // captures

                        for( int k = 2; k < captures.Length; k += 2 ) // skip group, already added
                        {
                            int native0 = captures[k];
                            int native1 = captures[k + 1];

                            group.AddCapture( index_converter.Convert( native0, native1, rangeKind ) );
                        }
                    }
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
