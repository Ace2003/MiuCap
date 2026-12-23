namespace MiaoCap.Core;

public readonly record struct CaptureRegion(int X, int Y, int Width, int Height)
{
    public bool IsValid => Width > 0 && Height > 0;

    public long Area => (long)Width * Height;

    public static CaptureRegion FromPoints(int x1, int y1, int x2, int y2)
    {
        var left = Math.Min(x1, x2);
        var top = Math.Min(y1, y2);
        var width = Math.Abs(x2 - x1);
        var height = Math.Abs(y2 - y1);
        return new CaptureRegion(left, top, width, height);
    }

    public CaptureRegion Intersect(CaptureRegion other)
    {
        var left = Math.Max(X, other.X);
        var top = Math.Max(Y, other.Y);
        var right = Math.Min(X + Width, other.X + other.Width);
        var bottom = Math.Min(Y + Height, other.Y + other.Height);
        return right <= left || bottom <= top
            ? default
            : new CaptureRegion(left, top, right - left, bottom - top);
    }
}
