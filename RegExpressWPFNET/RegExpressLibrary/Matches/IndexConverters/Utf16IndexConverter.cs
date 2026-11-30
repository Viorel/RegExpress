namespace RegExpressLibrary.Matches.IndexConverters;

public sealed class Utf16IndexConverter : IndexConverter
{
    public static Utf16IndexConverter Instance { get; } = new Utf16IndexConverter( );

    private Utf16IndexConverter( )
    {
    }

    public override Coordinates ConvertIndexLength( int nativeIndex, int nativeLength )
    {
        return new Coordinates( nativeIndex, nativeLength, nativeIndex, nativeLength );
    }
}
