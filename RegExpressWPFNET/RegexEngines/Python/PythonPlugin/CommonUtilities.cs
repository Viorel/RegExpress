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
    public static RegexMatches ProcessResponse( ICancellable cnc, string text, StreamReader streamReader, IndexConverter.IndexKindEnum indexKind, IndexConverter.RangeKindEnum rangeKind, bool separateNamedGroups )
    {
        List<IMatch> matches = [];
        SimpleTextGetter stg = new( text );
        IndexConverter index_converter = IndexConverter.Create( text, indexKind );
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
                    int native0 = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native1 = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    match = SimpleMatch.Create( index_converter.Convert( native0, native1, rangeKind ), stg );
                    match.AddDefaultGroup( );
                    matches.Add( match );
                }
                break;
                case "g":
                {
                    int native0 = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native1 = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    bool success = native0 >= 0 || native1 >= 0;

                    Debug.Assert( match != null );

                    int group_index = match.Groups.Count( );

                    string? name;
                    if( separateNamedGroups || !names.TryGetValue( group_index, out name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                    }
                }
                break;
                case "n":
                {
                    int i = int.Parse( m.Groups["i"].Value, CultureInfo.InvariantCulture );
                    int native0 = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native1 = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    bool success = native0 >= 0 || native1 >= 0;

                    Debug.Assert( match != null );

                    int group_index = match.Groups.Count( );

                    string? name;
                    if( !names.TryGetValue( i, out name ) ) name = group_index.ToString( CultureInfo.InvariantCulture );

                    if( !success )
                    {
                        match.AddFailedGroup( name );
                    }
                    else
                    {
                        match.AddSucceededGroup( index_converter.Convert( native0, native1, rangeKind ), name );
                    }
                }
                break;
                case "c":
                {
                    int native0 = int.Parse( m.Groups["s"].Value, CultureInfo.InvariantCulture );
                    int native1 = int.Parse( m.Groups["e"].Value, CultureInfo.InvariantCulture );

                    Debug.Assert( match != null );

                    SimpleGroup group = (SimpleGroup)match.Groups.Last( );

                    group.AddCapture( index_converter.Convert( native0, native1, rangeKind ) );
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

    [GeneratedRegex( @"^( (?<t>[Mgc]) \s (?<s>-?\d+) \s (?<e>-?\d+) | (?<t>N) \s (?<i>\d+) \s <(?<n>.*)> | (?<t>n) \s (?<i>\d+) \s (?<s>-?\d+) \s (?<e>-?\d+) )$", RegexOptions.ExplicitCapture | RegexOptions.IgnorePatternWhitespace )]
    private static partial Regex NMgcRegex( );
}
