import java.nio.charset.StandardCharsets;
import java.security.InvalidParameterException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;


class SafeREWorker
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

            String command = (String)input_json.get("command");

            String input_pattern = (String)input_json.get( "pattern");
            String input_text = (String)input_json.get( "text");
            JSONObject input_options = (JSONObject)input_json.get("options");

            int options = 0;
            if( GetBoolean( input_options, "CASE_INSENSITIVE")) options |= org.safere.Pattern.CASE_INSENSITIVE;
            if( GetBoolean( input_options, "COMMENTS")) options |= org.safere.Pattern.COMMENTS;
            if( GetBoolean( input_options, "DOTALL")) options |= org.safere.Pattern.DOTALL;
            if( GetBoolean( input_options, "LITERAL")) options |= org.safere.Pattern.LITERAL;
            if( GetBoolean( input_options, "MULTILINE")) options |= org.safere.Pattern.MULTILINE;
            if( GetBoolean( input_options, "UNICODE_CASE")) options |= org.safere.Pattern.UNICODE_CASE;
            if( GetBoolean( input_options, "UNICODE_CHARACTER_CLASS")) options |= org.safere.Pattern.UNICODE_CHARACTER_CLASS;
            if( GetBoolean( input_options, "UNIX_LINES")) options |= org.safere.Pattern.UNIX_LINES;

            is_debug =  GetBoolean( input_options, "debug");

            Integer region_start = GetInteger( input_options, "region_start");
            Integer region_end = GetInteger( input_options, "region_end");

            if( ( region_start == null) != ( region_end == null) )
            {
                throw new InvalidParameterException( "Both “start” and “end” must be entered or blank" );
            }

            Boolean use_anchoring_bounds = GetBoolean(input_options, "useAnchoringBounds");
            Boolean use_transparent_bounds  = GetBoolean(input_options, "useTransparentBounds");
            
            org.safere.Pattern pattern = org.safere.Pattern.compile( input_pattern, options);
            org.safere.Matcher matcher = pattern.matcher( input_text);

            if( region_start != null && region_end != null )
            {
                matcher.region( region_start, region_end );
            }

            matcher.useAnchoringBounds( use_anchoring_bounds );
            matcher.useTransparentBounds( use_transparent_bounds );

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> groups = new ArrayList<>();

                groups.add( matcher.start());
                groups.add( matcher.end());

                for( int i = 1; i <= matcher.groupCount(); ++i) // skip default group, already added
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

    static Integer GetInteger( JSONObject j, String k)
    {
        if( j == null) return null;
        
        Long l = (Long)j.get( k);

        return l == null ? null : l.intValue();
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
