namespace RegExpressLibrary.Matches.IndexConverters;

public sealed class IdentityIndexConverter : IndexConverter
{
    public static IdentityIndexConverter Instance { get; } = new IdentityIndexConverter( );

    private IdentityIndexConverter( )
    {
    }

    public override Coordinates ConvertIndexLength( int nativeIndex, int nativeLength )
    {
        return new Coordinates( nativeIndex, nativeLength, nativeIndex, nativeLength );
    }
}
