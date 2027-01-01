using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RegineWorker;

sealed class Program
{
    sealed class Input
    {
        public required string func { get; set; } // "exec", "matchAll"
        public required string pattern { get; set; }
        public required string text { get; set; }
        public InputOptions? options { get; set; }
    }

    sealed class InputOptions
    {
        public bool Global { get; set; }
        public bool IgnoreCase { get; set; }
        public bool Multiline { get; set; }
        public bool Sticky { get; set; }
        public bool Unicode { get; set; }
        public bool DotAll { get; set; }
        public bool HasIndices { get; set; }
        public bool UnicodeSets { get; set; }

        public string? ExecutionMode { get; set; }
        public Int64? MatchTimeout { get; set; }
        public Int32? TierUpThreshold { get; set; }
        public Int32? BacktrackBudget { get; set; }
        public bool UseCache { get; set; }
        public bool DisableIlCompilation { get; set; }
        public Int32? MaxIlExpandedNodes { get; set; }
        public Int32? MaxPatternLength { get; set; }
    }

    sealed class OutputNamedGroup
    {
        [JsonPropertyName( "n" )]
        public required string Name { get; init; }

        [JsonPropertyName( "i" )]
        public required int[] Indices { get; init; }
    }

    sealed class OutputMatch
    {
        [JsonPropertyName( "i" )]
        public required List<int> UnnamedGroups { get; init; }

        [JsonPropertyName( "g" )]
        public required List<OutputNamedGroup> NamedGroups { get; init; }
    }

    static void Main( string[] args )
    {
        try
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            string input_string = Console.In.ReadToEnd( );

            Input input = JsonSerializer.Deserialize<Input>( input_string )!;

            Regine.RegExpFlags flags = Regine.RegExpFlags.None;
            if( input.options != null )
            {
                if( input.options.Global ) flags |= Regine.RegExpFlags.Global;
                if( input.options.IgnoreCase ) flags |= Regine.RegExpFlags.IgnoreCase;
                if( input.options.Multiline ) flags |= Regine.RegExpFlags.Multiline;
                if( input.options.Sticky ) flags |= Regine.RegExpFlags.Sticky;
                if( input.options.Unicode ) flags |= Regine.RegExpFlags.Unicode;
                if( input.options.DotAll ) flags |= Regine.RegExpFlags.DotAll;
                if( input.options.HasIndices ) flags |= Regine.RegExpFlags.HasIndices;
                if( input.options.UnicodeSets ) flags |= Regine.RegExpFlags.UnicodeSets;
            }

            Regine.RegExpOptions default_options = Regine.RegExpOptions.Default;

            Regine.RegExpOptions options = new( )
            {
                ExecutionMode = input.options?.ExecutionMode switch
                {
                    "" or null => default_options.ExecutionMode,
                    "AutoTierUp" => Regine.RegExpExecutionMode.AutoTierUp,
                    "Interpreted" => Regine.RegExpExecutionMode.Interpreted,
                    "Compiled" => Regine.RegExpExecutionMode.Compiled,
                    "Linear" => Regine.RegExpExecutionMode.Linear,
                    "MicroJit" => Regine.RegExpExecutionMode.MicroJit,
                    _ => throw new Exception( $"Invalid ExecutionMode: '{input.options?.ExecutionMode}'" )
                },
                TierUpThreshold = input.options?.TierUpThreshold == null ? default_options.TierUpThreshold : input.options.TierUpThreshold.Value,
                BacktrackBudget = input.options?.BacktrackBudget == null ? default_options.BacktrackBudget : input.options.BacktrackBudget.Value,
                UseCache = input.options == null ? default_options.UseCache : input.options.UseCache,
                DisableIlCompilation = input.options == null ? default_options.DisableIlCompilation : input.options.DisableIlCompilation,
                MatchTimeout = input.options?.MatchTimeout == null ? Regine.RegExpOptions.InfiniteMatchTimeout : TimeSpan.FromMilliseconds( input.options.MatchTimeout.Value ),
                MaxIlExpandedNodes = input.options?.MaxIlExpandedNodes == null ? default_options.MaxIlExpandedNodes : input.options.MaxIlExpandedNodes.Value,
                MaxPatternLength = input.options?.MaxPatternLength == null ? default_options.MaxPatternLength : input.options.MaxPatternLength.Value,
            };

            Regine.RegExp re = new( input.pattern, flags, options );

            switch( input.func )
            {
            case "exec":
            {
                List<object> matches = [];
                Regine.RegExpMatch? match;
                int last_index = -2;

                while( ( match = re.Exec( input.text ) ) != null )
                {
                    if( last_index == match.Index ) throw new Exception( "No advance" );
                    last_index = match.Index;

                    matches.Add( CreateOutputMatch( match ) );

                    if( !flags.HasFlag( Regine.RegExpFlags.Global ) ) break;

                    if( re.LastIndex == match.Index )
                    {
                        if( char.IsSurrogate( input.text, match.Index ) )
                        {
                            re.LastIndex += 2;
                        }
                        else
                        {
                            ++re.LastIndex;
                        }
                    }
                }

                string output_json = JsonSerializer.Serialize( new { Matches = matches } );

                Console.Out.WriteLine( output_json );
            }
            break;

            case "matchAll":
            {
                List<object> matches = [];
                int last_index = -2;

                foreach( Regine.RegExpMatch match in re.MatchAll( input.text ) )
                {
                    if( last_index == match.Index ) throw new Exception( "No advance" );
                    last_index = match.Index;

                    matches.Add( CreateOutputMatch( match ) );
                }

                string output_json = JsonSerializer.Serialize( new { Matches = matches } );

                Console.Out.WriteLine( output_json );
            }
            break;

            default:
                throw new Exception( $"Invalid function: '{input.func}'" );
            }
        }
        catch( Exception exc )
        {
            string exception_name = exc.GetType( ).Name;
            if( exception_name != "Exception" )
            {
                Console.Error.WriteLine( $"{exception_name}: {exc.Message}" );
            }
            else
            {
                Console.Error.WriteLine( $"{exc.Message}" );
            }
        }
    }

    static OutputMatch CreateOutputMatch( Regine.RegExpMatch match )
    {
        List<int> groups = [];

        if( match.Indices == null ) // (if no 'HasIndices')
        {
            groups.AddRange( match.Index, match.Index + match.Length );
        }
        else
        {
            foreach( Regine.RegExpIndexPair pair in match.Indices )
            {
                if( !pair.Success )
                {
                    groups.AddRange( -1, -1 );
                }
                else
                {
                    groups.AddRange( pair.Start, pair.End );
                }
            }
        }

        List<OutputNamedGroup> named_groups = [];

        if( match.GroupIndices != null )
        {
            foreach( KeyValuePair<string, Regine.RegExpIndexPair> kvp in match.GroupIndices )
            {
                named_groups.Add( new OutputNamedGroup
                {
                    Name = kvp.Key,
                    Indices = !kvp.Value.Success ? [] : [kvp.Value.Start, kvp.Value.End]
                } );
            }
        }

        return new OutputMatch { UnnamedGroups = groups, NamedGroups = named_groups };
    }
}
