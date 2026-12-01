using System.Text;

namespace RegExpressLibrary.Matches.IndexConverters;

public sealed class Utf8IndexConverter( string text ) : IndexConverter
{
    readonly byte[] Utf8Bytes = Encoding.UTF8.GetBytes( text );
    static readonly UTF8Encoding TolerantEncoding = new( encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false ); // ('Encoding.UTF8' seems to be the same)
    static readonly UTF8Encoding IntolerantEncoding = new( encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true );

    public override Coordinates ConvertIndexLength( int nativeIndex, int nativeLength )
    {
        int native_end = nativeIndex + nativeLength;
        int char_start;
        int char_end;
        Coordinates.IssueEnum issue;

        try
        {
            char_start = IntolerantEncoding.GetCharCount( Utf8Bytes, 0, nativeIndex );
            char_end = IntolerantEncoding.GetCharCount( Utf8Bytes, 0, native_end );
            issue = Coordinates.IssueEnum.None;
        }
        catch( System.Text.DecoderFallbackException )
        {
            char_start = TolerantEncoding.GetCharCount( Utf8Bytes, 0, nativeIndex );
            char_end = TolerantEncoding.GetCharCount( Utf8Bytes, 0, native_end );
            issue = Coordinates.IssueEnum.BadUtf8Location;
        }

        int char_length = char_end - char_start;

        return new Coordinates( nativeIndex, nativeLength, char_start, char_length, issue );
    }
}
