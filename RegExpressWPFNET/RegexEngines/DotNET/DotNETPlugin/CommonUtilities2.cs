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

sealed class Rootobject2
{
    public required int[][] Matches { get; set; }
}

static class CommonUtilities2
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject2 rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<SimpleMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( int[] m in rootObject.Matches )
        {
            if( cnc.IsCancellationRequested ) break;

            SimpleMatch match;

            {
                int native0 = m[0];
                int native1 = m[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );

                match.AddDefaultGroup( );
            }

            for( int i = 2; i < m.Length; i += 2 ) // skip default group
            {
                int group_index = i / 2;

                int native0 = m[i];
                int native1 = m[i + 1];

                bool success = native0 >= 0 && native1 >= 0;
                string name = group_index.ToString( CultureInfo.InvariantCulture );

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
