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

internal sealed class Rootobject1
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

internal static class CommonUtilities1
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject1 rootObject, bool tryNames, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject.matches.Length == 0 ) return RegexMatches.Empty;

        List<SimpleMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( Match m in rootObject.matches )
        {
            if( cnc.IsCancellationRequested ) break;

            if( m.g.Length < 2 || ( m.g.Length % 2 ) != 0 ) throw new Exception( $"Invalid length: {m.g.Length}." );

            SimpleMatch match;

            // match and default group

            {
                int native0 = m.g[0];
                int native1 = m.g[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            // other groups

            for( int i = 2; i < m.g.Length; i += 2 ) // skip default group
            {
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

            foreach( var ng in m.ng )
            {
                string name = ng.n;
                int native0 = ng.r[0];
                int native1 = ng.r[1];

                bool success = native0 >= 0 && native1 >= 0;

                if( !tryNames )
                {
                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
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
                        Coordinates coordinates = index_converter.Convert( native0, native1, rangeKind );

                        try
                        {
                            SimpleGroup? existing_group = (SimpleGroup?)match.Groups.Skip( 1 ).SingleOrDefault( g => g.Success && g.Coordinates.NativeIndex == coordinates.NativeIndex && g.Coordinates.NativeLength == coordinates.NativeLength );

                            if( existing_group == null )
                            {
                                Debug.Fail( "Orphan named group" );

                                match.AddSucceededGroup( coordinates, name );
                            }
                            else
                            {
                                existing_group.SetName( name );
                            }
                        }
                        catch( InvalidOperationException )
                        {
                            // more than one

                            match.AddSucceededGroup( coordinates, name );
                        }
                    }
                }
            }

            matches.Add( match );
        }

        return new RegexMatches( matches.Count, matches );
    }
}
