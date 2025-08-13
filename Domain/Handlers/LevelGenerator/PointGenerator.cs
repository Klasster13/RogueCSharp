using Rogue.Domain.Entities;
using Rogue.Domain.Entities.LevelComponents;

namespace Rogue.Domain.Handlers.LevelGenerator;

public static class PointGenerator
{
    public static Point GeneratePoint(Level level, Room room)
    {
        List<Point> freePoints = [];

        for (int y = room.TopLeft.Y + 1; y < room.BotRight.Y; y++)
        {
            for (int x = room.TopLeft.X + 1; x < room.BotRight.X; x++)
            {
                var point = new Point(y, x);
                if (IsPointFree(level, room, point))
                {
                    freePoints.Add(point);
                }
            }
        }
        return freePoints.Count > 0
            ? freePoints[Randomizer.Next(freePoints.Count)]
            : Point.Base;
    }

    private static bool IsPointFree(Level level, Room room, Point point)
    {
        return !room.Items.Any(obj => obj.Point == point)
            && !level.Enemies.Any(enemy => enemy.Point == point)
            && level.Exit.Point != point;
    }
}
