import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import org.json.simple.JSONObject;
import org.json.simple.parser.JSONParser;

class RegulatorWorker
{

    private static void DoMatchRe2( String pattern, String text, JSONObject input_options, boolean is_debug)
    {
        try
        {
            io.airlift.slice.Slice pattern_slice = io.airlift.slice.Slices.utf8Slice( pattern);
            io.airlift.slice.Slice text_slice = io.airlift.slice.Slices.utf8Slice( text);

            io.airlift.regulator.Re2.Options compile_options = io.airlift.regulator.Re2.Options.defaults();

            compile_options.setAnyByteEscape( GetBoolean( input_options, "AnyByteEscape"));
            compile_options.setCaseSensitive( GetBoolean( input_options, "CaseSensitive"));
            compile_options.setDotMatchesNewline( GetBoolean( input_options, "DotMatchesNewline"));
            compile_options.setEmptyMatchAfterMatch( GetBoolean( input_options, "EmptyMatchAfterMatch"));
            compile_options.setExtendedUnicodeProperties( GetBoolean( input_options, "ExtendedUnicodeProperties"));
            compile_options.setLiteral( GetBoolean( input_options, "Literal"));
            compile_options.setLongestMatch( GetBoolean( input_options, "LongestMatch"));
            compile_options.setNeverCapture( GetBoolean( input_options, "NeverCapture"));
            compile_options.setNeverNewline( GetBoolean( input_options, "NeverNewline"));
            compile_options.setOneLine( GetBoolean( input_options, "OneLine"));
            compile_options.setPerlClasses( GetBoolean( input_options, "PerlClasses"));
            compile_options.setPosixSyntax( GetBoolean( input_options, "PosixSyntax"));
            compile_options.setUtf8EmptyMatchBoundaries( GetBoolean( input_options, "Utf8EmptyMatchBoundaries"));
            compile_options.setWordBoundary( GetBoolean( input_options, "WordBoundary"));

            String byteFrequencies = input_options == null ? null : (String)input_options.get( "ByteFrequencies");

            if( byteFrequencies != null && ! byteFrequencies.isBlank())
            {
                switch( byteFrequencies) 
                {
                case "None":
                    // default
                    break;
                case "uniform":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.uniform());
                    break;
                case "englishText":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.englishText());
                    break;
                case "json":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.json());
                    break;
                default:
                    throw new Exception( "Invalid byteFrequencies: '" + byteFrequencies + "'");
                }
            }

            {
                Long val = GetLong( input_options, "MaxMemory");
                if( val != null) compile_options.setMaxMemory( val);
            }

            io.airlift.regulator.Re2 regexp = io.airlift.regulator.Re2.compile( pattern_slice, compile_options);
            io.airlift.regulator.RegexpMatcher matcher = regexp.matcher( text_slice);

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

            for( Map.Entry<Integer,String> kvp : regexp.capturingGroupNames().entrySet())
            {
                Integer group_index = kvp.getKey();

                while( names.size() <= group_index)
                {
                    names.add( null);
                }

                names.set( group_index, kvp.getValue());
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

    private static void DoMatchRust( String pattern, String text, JSONObject input_options, boolean is_debug)
    {
        try
        {
            io.airlift.slice.Slice pattern_slice = io.airlift.slice.Slices.utf8Slice( pattern);
            io.airlift.slice.Slice text_slice = io.airlift.slice.Slices.utf8Slice( text);

            io.airlift.regulator.RustRegexp.Options compile_options = io.airlift.regulator.RustRegexp.Options.defaults();

            compile_options.setCaseInsensitive( GetBoolean( input_options, "CaseInsensitive"));
            compile_options.setMultiline(GetBoolean( input_options, "Multiline"));
            compile_options.setDotMatchesNewline(GetBoolean( input_options, "DotMatchesNewline"));
            compile_options.setCrlf(GetBoolean( input_options, "Crlf"));
            compile_options.setSwapGreed(GetBoolean( input_options, "SwapGreed"));
            compile_options.setComments(GetBoolean( input_options, "Comments"));
            compile_options.setUnicode(GetBoolean( input_options, "Unicode"));
            compile_options.setOctal(GetBoolean( input_options, "Octal"));
            compile_options.setBytes(GetBoolean( input_options, "Bytes"));

            String byteFrequencies = input_options == null ? null : (String)input_options.get( "ByteFrequencies");

            if( byteFrequencies != null && ! byteFrequencies.isBlank())
            {
                switch( byteFrequencies) 
                {
                case "None":
                    // default
                    break;
                case "uniform":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.uniform());
                    break;
                case "englishText":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.englishText());
                    break;
                case "json":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.json());
                    break;
                default:
                    throw new Exception( "Invalid byteFrequencies: '" + byteFrequencies + "'");
                }
            }

            {
                Long val = GetLong( input_options, "MaxMemory");
                if( val != null) compile_options.setMaxMemory( val);
            }
            {
                Integer val = GetInteger( input_options, "NestLimit");
                if( val != null) compile_options.setNestLimit( val);
            }

            io.airlift.regulator.RustRegexp regexp = io.airlift.regulator.RustRegexp.compile( pattern_slice, compile_options);
            io.airlift.regulator.RegexpMatcher matcher = regexp.matcher( text_slice);

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> unnamed_groups = new ArrayList<>();

                for( int i = 0; i <= matcher.groupCount(); ++i)
                {
                    unnamed_groups.add( matcher.start( i));
                    unnamed_groups.add( matcher.end( i));
                }

                matches.add( unnamed_groups);
            }

            ArrayList<Object> names = new ArrayList<>();

            for( Map.Entry<Integer,String> kvp : regexp.capturingGroupNames().entrySet())
            {
                Integer group_index = kvp.getKey();

                while( names.size() <= group_index)
                {
                    names.add( null);
                }

                names.set( group_index, kvp.getValue());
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

    private static void DoMatchJava( String pattern, String text, JSONObject input_options, boolean is_debug)
    {
        try
        {
            io.airlift.slice.Slice pattern_slice = io.airlift.slice.Slices.utf8Slice( pattern);
            io.airlift.slice.Slice text_slice = io.airlift.slice.Slices.utf8Slice( text);

            io.airlift.regulator.JavaRegexp.Options compile_options = io.airlift.regulator.JavaRegexp.Options.defaults();

            compile_options.setCaseInsensitive( GetBoolean( input_options, "CaseInsensitive"));
            compile_options.setComments(GetBoolean( input_options, "Comments"));
            compile_options.setDotMatchesNewline(GetBoolean( input_options, "DotMatchesNewline"));
            compile_options.setLiteral(GetBoolean( input_options, "Literal"));
            compile_options.setMultiline(GetBoolean( input_options, "Multiline"));
            compile_options.setUnicodeCase(GetBoolean( input_options, "UnicodeCase"));
            compile_options.setUnicodeCharacterClasses(GetBoolean( input_options, "UnicodeCharacterClasses"));
            compile_options.setUnixLines(GetBoolean( input_options, "UnixLines"));

            String byteFrequencies = input_options == null ? null : (String)input_options.get( "ByteFrequencies");

            if( byteFrequencies != null && ! byteFrequencies.isBlank())
            {
                switch( byteFrequencies) 
                {
                case "None":
                    // default
                    break;
                case "uniform":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.uniform());
                    break;
                case "englishText":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.englishText());
                    break;
                case "json":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.json());
                    break;
                default:
                    throw new Exception( "Invalid byteFrequencies: '" + byteFrequencies + "'");
                }
            }

            {
                Long val = GetLong( input_options, "MaxMemory");
                if( val != null) compile_options.setMaxMemory( val);
            }

            io.airlift.regulator.JavaRegexp regexp = io.airlift.regulator.JavaRegexp.compile( pattern_slice, compile_options);
            io.airlift.regulator.RegexpMatcher matcher = regexp.matcher( text_slice);

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> unnamed_groups = new ArrayList<>();

                for( int i = 0; i <= matcher.groupCount(); ++i)
                {
                    unnamed_groups.add( matcher.start( i));
                    unnamed_groups.add( matcher.end( i));
                }

                matches.add( unnamed_groups);
            }

            ArrayList<Object> names = new ArrayList<>();

            for( Map.Entry<Integer,String> kvp : regexp.capturingGroupNames().entrySet())
            {
                Integer group_index = kvp.getKey();

                while( names.size() <= group_index)
                {
                    names.add( null);
                }

                names.set( group_index, kvp.getValue());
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

    private static void DoMatchTrinoJoni( String pattern, String text, JSONObject input_options, boolean is_debug)
    {
        try
        {
            io.airlift.slice.Slice pattern_slice = io.airlift.slice.Slices.utf8Slice( pattern);
            io.airlift.slice.Slice text_slice = io.airlift.slice.Slices.utf8Slice( text);

            io.airlift.regulator.TrinoRegexp.Options compile_options = io.airlift.regulator.TrinoRegexp.Options.defaults();

            String byteFrequencies = input_options == null ? null : (String)input_options.get( "ByteFrequencies");

            if( byteFrequencies != null && ! byteFrequencies.isBlank())
            {
                switch( byteFrequencies) 
                {
                case "None":
                    // default
                    break;
                case "uniform":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.uniform());
                    break;
                case "englishText":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.englishText());
                    break;
                case "json":
                    compile_options.setByteFrequencies( io.airlift.regulator.ByteFrequencies.json());
                    break;
                default:
                    throw new Exception( "Invalid byteFrequencies: '" + byteFrequencies + "'");
                }
            }

            {
                Long val = GetLong( input_options, "MaxMemory");
                if( val != null) compile_options.setMaxMemory( val);
            }

            io.airlift.regulator.TrinoRegexp regexp = io.airlift.regulator.TrinoRegexp.compile( pattern_slice, compile_options);
            io.airlift.regulator.TrinoRegexpMatcher matcher = regexp.matcher( text_slice);

            ArrayList<Object> matches = new ArrayList<>();

            while( matcher.find())
            {
                ArrayList<Number> unnamed_groups = new ArrayList<>();

                for( int i = 0; i <= matcher.groupCount(); ++i)
                {
                    unnamed_groups.add( matcher.start( i));
                    unnamed_groups.add( matcher.end( i));
                }

                matches.add( unnamed_groups);
            }

            ArrayList<Object> names = new ArrayList<>();

            for( Map.Entry<Integer,String> kvp : regexp.capturingGroupNames().entrySet())
            {
                Integer group_index = kvp.getKey();

                while( names.size() <= group_index)
                {
                    names.add( null);
                }

                names.set( group_index, kvp.getValue());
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

    private static void DoMatchTrinoLike( String pattern, String text, JSONObject input_options, boolean is_debug)
    {
        try
        {
            io.airlift.slice.Slice pattern_slice = io.airlift.slice.Slices.utf8Slice( pattern);
            io.airlift.slice.Slice text_slice = io.airlift.slice.Slices.utf8Slice( text);

            io.airlift.regulator.TrinoLikePattern.Options compile_options = io.airlift.regulator.TrinoLikePattern.Options.defaults();

            {
                Integer escape = GetInteger( input_options, "Escape");
                if( escape != null) compile_options.setEscape( escape);
            }

            io.airlift.regulator.TrinoLikePattern regexp = io.airlift.regulator.TrinoLikePattern.compile( pattern_slice, compile_options);
            boolean matches = regexp.matches( text_slice);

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

    public static void main( String[] args) 
    {
        boolean is_debug = false;

        try 
        {
            byte[] input_bytes = System.in.readAllBytes();
            String input = new String( input_bytes, StandardCharsets.UTF_8);

            JSONParser parser = new JSONParser();
            JSONObject input_json = (JSONObject)parser.parse( input); // TODO: use reader

            String kind = (String)input_json.get( "kind");

            if( kind == null || kind.isBlank())
            {
                ErrLn( "'kind' was not specified");

                return;
            }

            String input_pattern = (String)input_json.get( "pattern");
            String input_text = (String)input_json.get( "text");
            JSONObject input_options = (JSONObject)input_json.get( "options");

            switch(kind)
            {
                case "RE2":
                    DoMatchRe2( input_pattern, input_text, input_options, is_debug);
                    break;
                case "Rust":
                    DoMatchRust( input_pattern, input_text, input_options, is_debug);
                    break;
                case "Java":
                    DoMatchJava( input_pattern, input_text, input_options, is_debug);
                    break;
                case "TrinoJoni":
                    DoMatchTrinoJoni( input_pattern, input_text, input_options, is_debug);
                    break;
                case "TrinoLike":
                    DoMatchTrinoLike( input_pattern, input_text, input_options, is_debug);
                    break;
                default:
                    ErrLn( "'kind' is invalid: '" + kind + "'");
                    break;
            }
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
