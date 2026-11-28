import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Set;
import java.util.TreeSet;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;


class RE2JWorker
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

            String input_pattern = (String)input_json.get( "pattern");
            String input_text = (String)input_json.get( "text");
            JSONObject input_options = (JSONObject)input_json.get("options");

            int options = 0;
            if( GetBoolean( input_options, "CASE_INSENSITIVE")) options |= com.google.re2j.Pattern.CASE_INSENSITIVE;
            if( GetBoolean( input_options, "DOTALL")) options |= com.google.re2j.Pattern.DOTALL;
            if( GetBoolean( input_options, "MULTILINE")) options |= com.google.re2j.Pattern.MULTILINE;

            // re2j specific
            if( GetBoolean( input_options, "DISABLE_UNICODE_GROUPS")) options |= com.google.re2j.Pattern.DISABLE_UNICODE_GROUPS;
            if( GetBoolean( input_options, "LONGEST_MATCH")) options |= com.google.re2j.Pattern.LONGEST_MATCH;
            
            is_debug =  GetBoolean( input_options, "debug");

            com.google.re2j.Pattern pattern = com.google.re2j.Pattern.compile( input_pattern, options);
            com.google.re2j.Matcher matcher = pattern.matcher( input_text);

            Set<String> possible_names = new TreeSet<String>();
            {
                java.util.regex.Matcher m = java.util.regex.Pattern.compile( "\\(\\s*\\?<\\s*([a-z][a-z0-9\\s]*)>", java.util.regex.Pattern.CASE_INSENSITIVE).matcher( input_pattern);
        
                while( m.find()) 
                {
                    String possible_name = m.group(1);
                    possible_name = possible_name.replaceAll( "\\s+", "");
                    possible_names.add( possible_name);
                }
            }

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> unnamed_groups = new ArrayList<>();

                for( int i = 0; i <= matcher.groupCount(); ++i)
                {
                    unnamed_groups.add( matcher.start( i));
                    unnamed_groups.add( matcher.end( i));
                }

                ArrayList<Object> named_groups = new ArrayList<>();
                for( String name : possible_names)
                {
                    try
                    {
                        HashMap<String, Object> named_group = new HashMap<>();
                        named_group.put( "r", Arrays.asList( matcher.start( name), matcher.end( name)));
                        named_group.put( "n", name);

                        named_groups.add( named_group);
                    }
                    catch( IllegalArgumentException exc)
                    {
                        // group name not found; ignore
                    }
                }

                HashMap<String, Object> match = new HashMap<>();
                match.put( "g", unnamed_groups);
                match.put( "ng", named_groups);
                
                matches.add( match);
            }

            HashMap<String, Object> result = new HashMap<>();
            result.put( "matches", matches);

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
