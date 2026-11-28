using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace ZigPlugin;

sealed class Rootobject
{
    public string?[]? names { get; set; }
    public required int[][]? matches { get; set; }
}

static class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject )
    {
        if( rootObject.matches == null || rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        Utf8IndexConverter index_converter = new( text );
        SimpleTextGetter? stg = new( text );

        foreach( var m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.Length < 2 || ( m.Length % 2 ) != 0 ) throw new Exception( $"Invalid response array length: {m.Length}" );

            SimpleMatch match;

            {
                int native_start = m[0];
                int native_end = m[1];

                match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), stg );
                match.AddDefaultGroup( );
            }

            for( int i = 2; i < m.Length; i += 2 )
            {
                int group_index = i / 2;

                string? name = rootObject.names != null && group_index <= rootObject.names.Length ? rootObject.names[group_index - 1] : null;
                name ??= group_index.ToString( CultureInfo.InvariantCulture );

                int native_start = m[i];
                int native_end = m[i + 1];

                if( native_start < 0 || native_end < 0 )
                {
                    match.AddFailedGroup( name );
                }
                else
                {
                    match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
