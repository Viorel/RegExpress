using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace RustPlugin;


sealed class Rootobject2
{
    //public required string[] names { get; set; } // (in 'regexr', the order does not corresponds to groups)
    public required Match2[] matches { get; set; }
}

sealed class Match2
{
    public required int[] g { get; set; }
    public required Ng2[] ng { get; set; }
}

sealed class Ng2
{
    public required string n { get; set; }
    public required int[] r { get; set; } // start, end
}

internal static class CommonUtilities2
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject2 rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );
        SimpleTextGetter? stg = new( text );

        foreach( Match2 m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.g.Length < 2 || ( m.g.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.g.Length}." );

            // match and main group

            SimpleMatch match;

            {
                int native0 = m.g[0];
                int native1 = m.g[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.g.Length; i += 2 )
            {
                if( cnc.IsCancellationRequested ) break;

                int group_index = i / 2;

                int native0 = m.g[i];
                int native1 = m.g[i + 1];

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

            // named groups

            foreach( Ng2 ng in m.ng )
            {
                if( cnc.IsCancellationRequested ) break;

                bool success = ng.r != null;

                if( !success )
                {
                    match.AddFailedGroup( ng.n );
                }
                else
                {
                    if( ng.r!.Length != 2 ) throw new Exception( $"Invalid length: {ng.r.Length}." );

                    int native0 = ng.r[0];
                    int native1 = ng.r[1];

                    match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), ng.n );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
