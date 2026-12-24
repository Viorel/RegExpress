import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.ArrayList;
import java.util.HashMap;

import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;


class CorvusEcma262Worker
{
    public static void main( String[] args) 
    {
        boolean is_debug = false;

        try 
        {
            byte[] input_bytes = System.in.readAllBytes();
            String input = new String( input_bytes, StandardCharsets.UTF_8);

            JSONParser parser = new JSONParser();
            JSONObject input_json = (JSONObject)parser.parse(input); // TODO: use reader

            is_debug =  GetBoolean( input_json, "debug");

            String pattern = (String)input_json.get( "pattern");
            String text = (String)input_json.get( "text");
            String flags = (String)input_json.get( "flags");
            String unicode_version_s = (String)input_json.get( "unicode_version");
            Long timeout = GetLong(input_json, "timeout");

            if( flags == null) flags = "";

            io.github.corvusdotnet.regex.ecma262.UnicodeVersion unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.DEFAULT;

            if( unicode_version_s != null)
            {
                switch( unicode_version_s)
                {
                    case "DEFAULT": unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.DEFAULT; break;
                    case "V13": unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.V13; break;
                    case "V17": unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.V17; break;
                    case "V18": unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.V18; break;
                    case "LATEST": unicode_version = io.github.corvusdotnet.regex.ecma262.UnicodeVersion.LATEST; break;
                    default:
                        throw new Exception("Invalid unicode_version: '" + unicode_version_s + "'");
                }
            }

            Duration timeout_duration = io.github.corvusdotnet.regex.ecma262.Regex.defaultMatchTimeout();
            if( timeout != null) timeout_duration = Duration.ofMillis( timeout);

            io.github.corvusdotnet.regex.ecma262.Regex.Builder builder = 
                io.github.corvusdotnet.regex.ecma262.Regex.builder( pattern)
                .flags( flags)
                .matchTimeout( timeout_duration)
                .unicodeVersion( unicode_version);

            io.github.corvusdotnet.regex.ecma262.Regex re = builder.build();

            io.github.corvusdotnet.regex.ecma262.Matches matches = re.matches( text);
            io.github.corvusdotnet.regex.ecma262.Captures captures = re.newCaptures();

            ArrayList<Object> names = new ArrayList<>();
            ArrayList<Object> output_matches = new ArrayList<>();

            while( matches.next( captures))
            {
                ArrayList<Number> output_groups = new ArrayList<>();

                for( int i = 0; i < captures.length(); ++i)
                {
                    if( ! captures.matched( i))
                    {
                        output_groups.add( -1);
                        output_groups.add( -1);
                    }
                    else
                    {
                        output_groups.add( captures.start( i));
                        output_groups.add( captures.end( i));
                    }
                }

                output_matches.add(output_groups);

                for( String name : re.groupNames())
                {
                    int group_index = captures.named( name);

                    if( group_index < 0) continue;

                    //OutLn( "Name: " + name + " " + group_index);

                    while( names.size() <= group_index)
                    {
                        names.add( null);
                    }

                    names.set( group_index, name);
                }
            }

            HashMap<String, Object> result = new HashMap<>();
            result.put( "names", names);
            result.put( "matches", output_matches);

            String json = JSONObject.toJSONString( result);

            OutLn( json);

            System.exit( 0);
        } 
        catch( Exception e) 
        {
            if( is_debug)
            {
                e.printStackTrace();
            }
            else
            {
                ErrLn( e.toString());
            }
        }
    }

    static Boolean GetBoolean( JSONObject j, String k)
    {
        return j != null && j.containsKey( k) && (Boolean)j.get(k);
    }

    static Long GetLong( JSONObject j, String k)
    {
        if( j == null) return null;
        
        Long l = (Long)j.get( k);

        return l;
    }

    static void OutLn( String text)
    {
        System.out.writeBytes( text.getBytes( StandardCharsets.UTF_8));
        System.out.writeBytes( "\r\n".getBytes( StandardCharsets.UTF_8));
    }

    static void ErrLn( String text)
    {
        System.err.writeBytes( text.getBytes( StandardCharsets.UTF_8));
        System.err.writeBytes( "\r\n".getBytes( StandardCharsets.UTF_8));
    }
}
