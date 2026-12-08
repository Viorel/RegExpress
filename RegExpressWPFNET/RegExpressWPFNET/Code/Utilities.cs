using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Documents;


namespace RegExpressWPFNET.Code;

static class Utilities
{
    static readonly LengthConverter LengthConverter = new( );


    public static int LineNumber( [CallerLineNumber] int lineNumber = 0 ) => lineNumber;

    public static string SubstringFromTo( string text, int from, int toExcluding )
    {
        from = Math.Max( 0, from );
        toExcluding = Math.Min( text.Length, toExcluding );

        if( from >= toExcluding ) return string.Empty;

        return text[from..toExcluding];
    }

    public static double PixelsFromInvariantString( string value ) => (double)LengthConverter.ConvertFromInvariantString( value )!;

    public static double PointsFromInvariantString( string value )
    {
        double r = (double)LengthConverter.ConvertFromInvariantString( "1pt" )!;

        return PixelsFromInvariantString( value ) * r;
    }

    [Conditional( "DEBUG" )]
    public static void DbgSimpleLog( Exception exc, [CallerFilePath] string? filePath = null, [CallerMemberName] string? memberName = null, [CallerLineNumber] int lineNumber = 0 )
    {
        Debug.WriteLine( $"*** {exc.GetType( ).Name} in {memberName}:{lineNumber}" );
    }

    public static void DbgSaveXAML( string filename, FlowDocument doc )
    {
        try
        {
            TextRange r = new( doc.ContentStart, doc.ContentEnd );

            using FileStream fs = File.OpenWrite( filename );

            r.Save( fs, DataFormats.Xaml, true );
        }
        catch( Exception exc )
        {
            _ = exc;
            if( Debugger.IsAttached ) Debugger.Break( );
        }
    }

    public static void DbgLoadXAML( FlowDocument doc, string filename )
    {
        try
        {
            TextRange r = new( doc.ContentStart, doc.ContentEnd );

            using FileStream fs = File.OpenRead( filename );

            r.Load( fs, DataFormats.Xaml );
        }
        catch( Exception exc )
        {
            _ = exc;
            if( Debugger.IsAttached ) Debugger.Break( );
        }
    }
}
