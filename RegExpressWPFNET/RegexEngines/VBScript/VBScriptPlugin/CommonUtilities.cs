using System;
using System.Collections.Generic;
using System.Text;

namespace VBScriptPlugin;

internal static class CommonUtilities
{
    public static string ToArg( string text )
    {
        StringBuilder sb = new( );
        bool is_open_segment = false;

        foreach( char c in text )
        {
            if( char.IsAsciiLetterOrDigit( c ) )
            {
                if( is_open_segment )
                {
                    sb.Append( c );
                }
                else
                {
                    if( sb.Length == 0 )
                    {
                        sb.Append( '\'' ).Append( c );
                    }
                    else
                    {
                        sb.Append( "&'" ).Append( c );
                    }

                    is_open_segment = true;
                }
            }
            else
            {
                if( is_open_segment )
                {
                    sb.Append( '\'' );
                }

                if( sb.Length != 0 )
                {
                    sb.Append( '&' );
                }

                sb.Append( "ChrW(&H" ).Append( ( (uint)c ).ToString( "X" ) ).Append( ')' );

                is_open_segment = false;
            }
        }

        if( is_open_segment )
        {
            sb.Append( '\'' );
        }

        string r = sb.ToString( );

        if( r.Length == 0 ) r = "''";

        return r;
    }
}
