using RegExpressLibrary;
using RegExpressLibrary.Matches;
using RegExpressLibrary.Matches.IndexConverters;
using RegExpressLibrary.Matches.Simple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace PythonPlugin;

static partial class CommonUtilities
{
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, StreamReader streamReader )
    {
        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        CodepointIndexConverter index_converter = new( text );
        SimpleMatch? match = null;
        Dictionary<int, string> names = [];
        string? line;

        while( ( line = streamReader.ReadLine( ) ) != null )
        {
            if( cnc.IsCancellationRequested ) break;

            if( line.Length == 0 || line.StartsWith( "#" ) ) continue;

            Match m = NMgcRegex( ).Match( line );

            if( !m.Success )
            {
                if( Debugger.IsAttached ) Debugger.Break( );

                throw new Exception( "Internal error in Python engine." );
            }
            else
            {
                switch( m.Groups["t"].Value )
                {
                case "N":
                {
                    int index = int.Parse( m.Groups["i"].Value, CultureInfo.InvariantCulture );
                    string name = m.Groups["n"].Value;

                    Debug.Assert( !names.ContainsKey( index ) );

                    names[index] = name;
                }
                break;
                case "M":
                {
                    int native_start = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native_end = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    Debug.Assert( native_start >= 0 && native_end >= native_start );

                    match = SimpleMatch.Create( index_converter.ConvertStartEnd( native_start, native_end ), stg );
                    matches.Add( match );
                }
                break;
                case "g":
                {
                    int native_start = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native_end = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    bool success = native_start >= 0;

                    Debug.Assert( match != null );

                    int group_index = match.Groups.Count( );

                    string? name;
                    if( !names.TryGetValue( group_index, out name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        match.AddSucceededGroup( index_converter.ConvertStartEnd( native_start, native_end ), name );
                    }
                }
                break;
                case "c":
                {
                    int native_start = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native_end = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    Debug.Assert( match != null );

                    SimpleGroup group = (SimpleGroup)match.Groups.Last( );

                    group.AddCapture( index_converter.ConvertStartEnd( native_start, native_end ) );
                }
                break;
                default:
                    if( Debugger.IsAttached ) Debugger.Break( );

                    throw new Exception( "Internal error in Python engine." );
                }
            }
        }

        return new RegexMatches( matches.Count, matches );
    }

    [GeneratedRegex( @"^(?'t'[Mgc]) (?'s'-?\d+), (?'e'-?\d+)|(?'t'N) (?'i'\d+) <(?'n'.*)>$", RegexOptions.ExplicitCapture )]
    private static partial Regex NMgcRegex( );
}
