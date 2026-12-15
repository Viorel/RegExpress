using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace DotNETPlugin;

sealed class Rootobject3
{
    public required OutputMatch[] Matches { get; set; }
}

sealed class OutputMatch
{
    [JsonPropertyName( "i" )]
    public required int[] UnnamedGroups { get; set; }

    [JsonPropertyName( "g" )]
    public IList<OutputNamedGroup>? NamedGroups { get; set; }
}

sealed class OutputNamedGroup
{
    [JsonPropertyName( "n" )]
    public required string Name { get; set; }

    [JsonPropertyName( "i" )]
    public required int[] Indices { get; set; }
}


internal static class CommonUtilities3
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, Rootobject3 rootObject, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind )
    {
        if( rootObject == null || rootObject.Matches.Length == 0 ) return RegexMatches.Empty;

        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );

        foreach( OutputMatch native_match in rootObject.Matches )
        {
            if( cnc.IsCancellationRequested ) break;

            SimpleMatch match;

            {
                // match and default group

                Debug.Assert( native_match.UnnamedGroups.Length >= 2 );

                int native0 = native_match.UnnamedGroups[0];
                int native1 = native_match.UnnamedGroups[1];

                match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                match.AddDefaultGroup( );
            }

            {
                // other groups (including named groups)

                for( int i = 2; i < native_match.UnnamedGroups.Length; i += 2 )
                {
                    int group_index = i / 2;
                    string name = group_index.ToString( CultureInfo.InvariantCulture );

                    int native0 = native_match.UnnamedGroups[i];
                    int native1 = native_match.UnnamedGroups[i + 1];

                    bool success = native0 >= 0 && native1 >= 0;

                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                    }
                }
            }

            {
                // named groups

                if( native_match.NamedGroups != null )
                {
                    foreach( var m in native_match.NamedGroups )
                    {
                        string name = m.Name;
                        int[]? indices = m.Indices;
                        Debug.Assert( indices == null || indices.Length == 0 || indices.Length == 2 );

                        bool success = indices != null && indices.Length == 2;

                        if( !success )
                        {
                            match.AddFailedGroup( name );
                        }
                        else
                        {
                            int native0 = indices![0];
                            int native1 = indices![1];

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
