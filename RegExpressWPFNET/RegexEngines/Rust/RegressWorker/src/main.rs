#![allow(non_snake_case)]
//#![allow(unused_imports)]
//#![allow(unused_variables)]
//#![allow(unreachable_code)]

use std::io::Read;


fn main()
{

    let mut input = String::new();

    let r = std::io::stdin().read_to_string( & mut input );

    if r.is_err()
    {
        let err = r.unwrap_err();

        eprintln!( "Failed to read from 'stdin'");
        eprintln!( "{}", err);

        return;
    }

    let input = input.trim();

//println!("D: Input '{}'", input);

    let input_json = json::parse( &input);

    if input_json.is_err()
    {
        let err = input_json.unwrap_err();

        eprintln!( "Failed to parse input: {}", err);
        eprintln!( "Input: '{}'", input);

        return;
    }

    let input_json = input_json.unwrap();

    if ! input_json.is_object()
    {
        eprintln!( "Bad json: {}", input);

        return;
    }

    let pattern = input_json["pattern"].as_str().unwrap_or( "");
    let text = input_json["text"].as_str().unwrap_or( "");
    let options = &input_json["options"];

    let mut flags = regress::Flags::new(std::iter::empty::<u32>());
    flags.icase = options["case_insensitive"].as_bool().unwrap_or( false);
    flags.multiline = options["multi_line"].as_bool().unwrap_or( false);
    flags.dot_all = options["dot_matches_new_line"].as_bool().unwrap_or( false);
    flags.no_opt = options["no_opt"].as_bool().unwrap_or( false);
    flags.unicode = options["unicode"].as_bool().unwrap_or( false);
    flags.unicode_sets = options["unicode_sets"].as_bool().unwrap_or( false);

    let null_thing: Option<i32> = None;

    match regress::Regex::with_flags( pattern, flags)
    {
        Ok( re) =>
        {
            let mut matches = json::array![];

            for m in re.find_iter( text) 
            {
                let mut groups = json::array![];

                for g in m.groups()
                {
                    if let Some(g) = g
                    {
                        groups.push( g.start).unwrap();
                        groups.push( g.end).unwrap();
                    }
                    else
                    {
                        groups.push( -1).unwrap();
                        groups.push( -1).unwrap();
                    }
                }

                let mut named_groups = json::array![];

                for (n, r) in m.named_groups()
                {
                    let named_group;

                    if let Some(r) = r
                    {
                        named_group = json::object!
                        {
                            n: n,
                            r: json::array![ r.start, r.end ]
                        };
                    }
                    else
                    {
                        named_group = json::object!
                        {
                            n: n,
                            r: null_thing
                        };
                    }

                    named_groups.push( named_group).unwrap();
                }

                let one_match = json::object!
                {
                    g: groups,
                    ng: named_groups
                };

                matches.push( one_match).unwrap();
            }

            let output_json = json::stringify( json::object! { matches: matches });

            println!( "{}", output_json);
        },

        Err( err) =>
        {
            eprintln!( "{err}");
        }
    }

    return;
}
