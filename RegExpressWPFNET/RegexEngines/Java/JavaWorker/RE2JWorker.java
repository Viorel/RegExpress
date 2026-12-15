import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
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

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> groups = new ArrayList<>();

                for( int i = 0; i <= matcher.groupCount(); ++i)
                {
                    groups.add( matcher.start( i));
                    groups.add( matcher.end( i));
                }

                matches.add( groups);
            }

            ArrayList<Object> names = new ArrayList<>();

            for( Map.Entry<String,Integer> kvp : pattern.namedGroups().entrySet())
            {
                Integer group_index = kvp.getValue();

                while( names.size() <= group_index)
                {
                    names.add( null);
                }

                names.set( group_index, kvp.getKey());
            }

            HashMap<String, Object> result = new HashMap<>();
            result.put( "names", names);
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
