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
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject2 rootObject )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        Utf8IndexConverter index_converter = new( text );
        SimpleTextGetter? stg = new( text );

        foreach( Match2 m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.g.Length < 2 || ( m.g.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.g.Length}." );

            // match and main group

            SimpleMatch match;

            {
                int native_start = m.g[0];
                int native_end = m.g[1];

                Debug.Assert( native_start >= 0 && native_end >= native_start );

                match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.g.Length; i += 2 )
            {
                if( cnc.IsCancellationRequested ) break;

                int group_index = i / 2;

                int native_start = m.g[i];
                int native_end = m.g[i + 1];

                bool success = native_start >= 0 && native_end >= 0;

                string name = group_index.ToString( CultureInfo.InvariantCulture );

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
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

                    int native_start = ng.r[0];
                    int native_end = ng.r[1];

                    Debug.Assert( native_start >= 0 && native_end >= native_start );

                    match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), ng.n );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
