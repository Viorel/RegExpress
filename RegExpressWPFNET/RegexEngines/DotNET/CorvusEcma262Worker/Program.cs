using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CorvusEcma262Worker;

internal class Program
{
    sealed class Input
    {
        public required string pattern { get; set; }
        public required string text { get; set; }
        public InputOptions? options { get; set; }
    }

    sealed class InputOptions
    {
        public bool HasIndices { get; set; }
        public bool Global { get; set; }
        public bool IgnoreCase { get; set; }
        public bool Multiline { get; set; }
        public bool DotAll { get; set; }
        public bool Unicode { get; set; }
        public bool UnicodeSets { get; set; }
        public bool Sticky { get; set; }

        public string? UnicodeVersion { get; set; }
        public long? Timeout { get; set; }

        public bool Eager { get; set; }
    }

    sealed class Output
    {
        public List<List<OutputGroup>> Matches { get; } = [];
    }

    sealed class OutputGroup
    {
        [JsonPropertyName( "n" )]
        public required string Name { get; set; }

        [JsonPropertyName( "c" )]
        public List<int> Captures { get; set; } = [];
    }

    static void Main( string[] args )
    {
        try
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            string input_json = Console.In.ReadToEnd( );

            Input input = JsonSerializer.Deserialize<Input>( input_json )!;

            Corvus.Ecma262.RegularExpressions.RegexFlags flags = Corvus.Ecma262.RegularExpressions.RegexFlags.None;
            Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion unicode_version = Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.Default;
            Corvus.Ecma262.RegularExpressions.RegexBuildOptions build_options = Corvus.Ecma262.RegularExpressions.RegexBuildOptions.None;

            if( input.options != null )
            {
                if( input.options.HasIndices ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.HasIndices;
                if( input.options.Global ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.Global;
                if( input.options.IgnoreCase ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.IgnoreCase;
                if( input.options.Multiline ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.Multiline;
                if( input.options.DotAll ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.DotAll;
                if( input.options.Unicode ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.Unicode;
                if( input.options.UnicodeSets ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.UnicodeSets;
                if( input.options.Sticky ) flags |= Corvus.Ecma262.RegularExpressions.RegexFlags.Sticky;

                unicode_version = input.options.UnicodeVersion switch
                {
                    "Default" or "" => Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.Default,
                    "V13" => Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.V13,
                    "V17" => Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.V17,
                    "V18" => Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.V18,
                    "Latest" => Corvus.Ecma262.RegularExpressions.RegexUnicodeVersion.Latest,
                    _ => throw new InvalidOperationException( $"Unsupported Unicode Version: '{input.options.UnicodeVersion}'" )
                };

                if( input.options.Eager ) build_options |= Corvus.Ecma262.RegularExpressions.RegexBuildOptions.Eager;
            }

            Corvus.Ecma262.RegularExpressions.Regex re =
                    new( input.pattern,
                        flags,
                        input.options?.Timeout == null ? Corvus.Ecma262.RegularExpressions.Regex.DefaultMatchTimeout : TimeSpan.FromMilliseconds( input.options.Timeout.Value ),
                        Corvus.Ecma262.RegularExpressions.RegexEdition.Current,
                        unicode_version,
                        build_options
                        );

            Output output_matches = new( );// { Names = re.GetGroupNames( ) }; -- only named groups are included; discrepancy from .NET RegExp

            foreach( Corvus.Ecma262.RegularExpressions.Match match in re.Matches( input.text ) )
            {
                Debug.Assert( match.Success );

                List<OutputGroup> output_groups = [];

                foreach( Corvus.Ecma262.RegularExpressions.Group group in match.Groups )
                {
                    if( !group.Success )
                    {
                        output_groups.Add( new OutputGroup { Captures = [], Name = group.Name } );
                    }
                    else
                    {
                        // “ECMA-262 keeps only the last iteration's capture of a group under a quantifier, so there is never more than one.” 

                        List<int> c = [];

                        foreach( Corvus.Ecma262.RegularExpressions.Capture capture in group.Captures )
                        {
                            c.AddRange( capture.Index, capture.Length );
                        }

                        output_groups.Add( new OutputGroup { Captures = c, Name = group.Name } );
                    }
                }

                output_matches.Matches.Add( output_groups );
            }

            string output_json = JsonSerializer.Serialize( output_matches );

            Console.Out.WriteLine( output_json );
        }
        catch( Exception exc )
        {
            Console.Error.WriteLine( $"{exc.GetType( ).Name}: {exc.Message}" );
        }
    }
}
