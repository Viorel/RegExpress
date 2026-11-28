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
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject2 rootObject )
    {
        if( rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<SimpleMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IdentityIndexConverter index_converter = IdentityIndexConverter.Instance;

        foreach( int[] m in rootObject.Matches )
        {
            if( cnc.IsCancellationRequested ) break;

            SimpleMatch match;

            {
                int native_index = m[0];
                int native_length = m[1];

                Debug.Assert( native_index >= 0 && native_length >= 0 );

                match = SimpleMatch.Create( index_converter.ConvertIndexLength( native_index, native_length ), stg );

                match.AddDefaultGroup( );
            }

            for( int i = 2; i < m.Length; i += 2 ) // skip default group
            {
                int group_index = i / 2;

                int native_index = m[i];
                int native_length = m[i + 1];

                bool success = native_index >= 0 && native_length >= 0;
                string name = group_index.ToString( CultureInfo.InvariantCulture );

                if( !success )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    match.AddSucceededGroup( index_converter.ConvertIndexLength( native_index, native_length ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
