using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class GhostMoveStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    public override Point Move(Fighter fighter, Point topLeft, Point botRight, Point target)
    {
        if (fighter is not Ghost ghost) return fighter.Point;

        ghost.CheckVisibility();
        var currentPosition = ghost.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= ghost.AggroRange;


        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }
        return TeleportMovement(currentPosition, topLeft, botRight);
    }


    private Point TeleportMovement(Point start, Point topLeft, Point botRight)
    {
        List<Point> freePoints = [];

        for (int y = topLeft.Y + 1; y < botRight.Y; y++)
        {
            for (int x = topLeft.X + 1; x < botRight.X; x++)
            {
                var point = new Point(y, x);
                if (IsMoveAllowed(point))
                {
                    freePoints.Add(point);
                }
            }
        }
        return freePoints.Count > 0
            ? freePoints[Randomizer.Next(freePoints.Count)]
            : start;
    }
}
