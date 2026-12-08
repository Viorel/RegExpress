using System;

namespace RegExpressWPFNET.Code;

internal record struct SelectionInfo( int Start, int End )
{
    internal readonly int Length => Math.Abs( Start - End );

    public override readonly string ToString( ) => $"{Start}..{End}";

    public static SelectionInfo Void = new( -1, -1 );
}
