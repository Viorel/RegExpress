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

internal sealed class Rootobject
{
    public required Match[] matches { get; set; }
}

internal sealed class Match
{
    public required int[] g { get; set; }
    public required Ng[] ng { get; set; }
}

internal sealed class Ng
{
    public required string n { get; set; }
    public required int[] r { get; set; }
}

internal static class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject rootObject, bool utf8, bool tryNames )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<SimpleMatch> matches = [];
        IndexConverter index_converter = utf8 ? new Utf8IndexConverter( text ) : IdentityIndexConverter.Instance;
        SimpleTextGetter stg = new( text );

        foreach( Match m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.g.Length < 2 || ( m.g.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.g.Length}." );

            SimpleMatch match;

            // match and default group

            {
                int native_start = m.g[0];
                int native_end = m.g[1];

                Debug.Assert( native_start >= 0 && native_end >= native_start );

                match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.g.Length; i += 2 ) // skip default group
            {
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

            foreach( var ng in m.ng )
            {
                string name = ng.n;
                int native_start = ng.r[0];
                int native_end = ng.r[1];

                bool success = native_start >= 0 && native_end >= 0;

                if( !tryNames )
                {
                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        Debug.Assert( native_start >= 0 && native_end >= native_start );

                        match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                    }
                }
                else
                {
                    if( !success )
                    {
                        try
                        {
                            SimpleGroup? sg = (SimpleGroup?)match.Groups.Skip( 1 ).SingleOrDefault( g => !g.Success );

                            if( sg == null )
                            {
                                Debug.Fail( "Orphan named group" );

                                match.AddFailedGroup( name );
                            }
                            else
                            {
                                sg.SetName( name );
                            }
                        }
                        catch( InvalidOperationException )
                        {
                            // more than one

                            match.AddFailedGroup( name );
                        }
                    }
                    else
                    {
                        try
                        {
                            int native_length = native_end - native_start;
                            SimpleGroup? sg = (SimpleGroup?)match.Groups.Skip( 1 ).SingleOrDefault( g => g.Success && g.Coordinates.NativeIndex == native_start && g.Coordinates.NativeLength == native_length );

                            if( sg == null )
                            {
                                Debug.Fail( "Orphan named group" );

                                match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                            }
                            else
                            {
                                sg.SetName( name );
                            }
                        }
                        catch( InvalidOperationException )
                        {
                            // more than one

                            match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                        }
                    }
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
