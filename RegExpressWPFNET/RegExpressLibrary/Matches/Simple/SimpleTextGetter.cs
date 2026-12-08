using System;

namespace RegExpressLibrary.Matches.Simple;

public sealed class SimpleTextGetter( string text ) : ISimpleTextGetter
{
    #region ISimpleTextGetter

    public void ThrowIfInvalid( int charIndex, int charLength )
    {
        if( charIndex < 0 ) throw new ArgumentException( $"Negative index: {charIndex}" );
        if( charLength < 0 ) throw new ArgumentException( $"Negative length: {charLength}" );
        if( charIndex > text.Length ) throw new ArgumentException( $"Index too large: {charIndex}, text length: {text.Length}" );
        if( charIndex + charLength > text.Length ) throw new ArgumentException( $"Index+length too large. Index: {charIndex}, length: {charLength}, text length: {text.Length}" );
    }

    public string GetText( int charIndex, int charLength ) => text.Substring( charIndex, charLength );

    #endregion ISimpleTextGetter
}
