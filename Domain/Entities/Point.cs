namespace Rogue.Domain.Entities;

public record Point(int Y = 0, int X = 0)
{
    public static readonly Point Base = new(0, 0);

    public static bool CheckPoint(Point p) => p != Base;
}
