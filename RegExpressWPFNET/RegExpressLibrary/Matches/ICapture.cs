namespace RegExpressLibrary.Matches;

public interface ICapture
{
    Coordinates Coordinates { get; }

    public int CharIndex => Coordinates.CharIndex;
    public int CharLength => Coordinates.CharLength;
    public Coordinates.IssueEnum Issue => Coordinates.Issue;

    string Value { get; }
}
