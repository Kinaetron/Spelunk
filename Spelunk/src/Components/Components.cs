using System.Numerics;

namespace Spelunk.Components;

public readonly record struct Position
{
    private readonly Vector2 _rawPosition;
    public readonly int X;
    public readonly int Y;

    public Position(float x, float y)
    {
        _rawPosition = new Vector2(x, y);
        X = (int)float.Round(x);
        Y = (int)float.Round(y);
    }

    public Position(int x, int y)
    {
        _rawPosition = new Vector2(x, y);
        X = x;
        Y = y;
    }

    public Position(Vector2 v)
    {
        _rawPosition = v;
        X = (int)float.Round(v.X);
        Y = (int)float.Round(v.Y);
    }

    public static Position operator +(Position a, Vector2 b) =>
      new(a._rawPosition + b);

    public readonly Vector2 Value =>
       _rawPosition;
}

public readonly record struct Rectangle(int X, int Y, int Width, int Height)
{
    public int Left => X;
    public int Right => X + Width;
    public int Top => Y;
    public int Bottom => Y + Height;

    public bool Intersects(Rectangle other)
    {
        return other.Left < Right &&
               Left < other.Right &&
               other.Top < Bottom &&
               Top < other.Bottom;
    }

    public Rectangle GetWorldRectangle(Position position)
    {
        return new Rectangle(
            position.X + X,
            position.Y + Y,
            Width,
            Height);
    }
}