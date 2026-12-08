using System;
using System.Collections.Generic;
using System.Text;

namespace RegExpressLibrary.Matches;

public readonly struct Coordinates( int nativeIndex, int nativeLength, int charIndex, int charLength, Coordinates.IssueEnum issue = Coordinates.IssueEnum.None )
{
    public enum IssueEnum
    {
        None,
        BadUtf8Location,
    }

    public int NativeIndex { get; } = nativeIndex;
    public int NativeLength { get; } = nativeLength;

    public int CharIndex { get; } = charIndex;
    public int CharLength { get; } = charLength;

    public IssueEnum Issue { get; } = issue;
}
