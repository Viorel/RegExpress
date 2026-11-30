using System;
using System.Diagnostics;

namespace RegExpressLibrary.Matches.IndexConverters;

public abstract class IndexConverter
{
    public enum IndexKindEnum
    {
        None,
        Utf8,
        Utf16,
        Codepoint,
    }

    public enum RangeKindEnum
    {
        None,
        IndexLength,
        StartEnd,
    }

    public abstract Coordinates ConvertIndexLength( int nativeIndex, int nativeLength );

    public Coordinates ConvertStartEnd( int nativeStart, int nativeEnd )
    {
        return ConvertIndexLength( nativeStart, nativeEnd - nativeStart );
    }

    public Coordinates Convert( int native0, int native1, RangeKindEnum rangeKind )
    {
#if DEBUG
        switch( rangeKind )
        {
        case RangeKindEnum.IndexLength:
            Debug.Assert( native0 >= 0 && native1 >= 0 );
            break;
        case RangeKindEnum.StartEnd:
            Debug.Assert( native0 >= 0 && native1 >= native0 );
            break;
        default:
            Debug.Fail( $"{rangeKind}" );
            break;
        }
#endif

        return rangeKind switch
        {
            RangeKindEnum.IndexLength => ConvertIndexLength( native0, native1 ),
            RangeKindEnum.StartEnd => ConvertStartEnd( native0, native1 ),
            _ => throw new InvalidOperationException( )
        };
    }

    public static int GetLength( int native0, int native1, RangeKindEnum rangeKind )
    {
#if DEBUG
        switch( rangeKind )
        {
        case RangeKindEnum.IndexLength:
            Debug.Assert( native0 >= 0 && native1 >= 0 );
            break;
        case RangeKindEnum.StartEnd:
            Debug.Assert( native0 >= 0 && native1 >= native0 );
            break;
        default:
            Debug.Fail( $"{rangeKind}" );
            break;
        }
#endif

        return rangeKind switch
        {
            RangeKindEnum.IndexLength => native1,
            RangeKindEnum.StartEnd => native1 - native0,
            _ => throw new InvalidOperationException( )
        };
    }

    public static IndexConverter Create( string text, IndexKindEnum indexKind )
    {
        return indexKind switch
        {
            IndexConverter.IndexKindEnum.Utf8 => new Utf8IndexConverter( text ),
            IndexConverter.IndexKindEnum.Utf16 => Utf16IndexConverter.Instance,
            IndexConverter.IndexKindEnum.Codepoint => new CodepointIndexConverter( text ),
            _ => throw new NotSupportedException( $"Encoding not supported: {indexKind}" )
        };
    }
}
