using System;

namespace RegExpressLibrary.Matches.Simple;

public sealed class TrivialTextGetter( string value ) : ISimpleTextGetter
{
    #region ISimpleTextGetter

    public void ThrowIfInvalid( int charIndex, int charLength )
    {
        if( charLength != value.Length ) throw new ArgumentException( $"Invalid length: {charLength}, expected: {value.Length}" );
    }

    public string GetText( int index, int length ) => value;

    #endregion ISimpleTextGetter
}
