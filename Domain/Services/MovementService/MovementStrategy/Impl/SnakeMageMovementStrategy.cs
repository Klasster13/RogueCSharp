using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class SnakeMageMovementStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    public override Point Move(Fighter fighter, Point topLeft, Point topRight, Point target)
    {
        if (fighter is not SnakeMage snakeMage) return fighter.Point;

        var currentPosition = snakeMage.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= snakeMage.AggroRange;

        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }

        return MoveInRandomDiagonal(snakeMage, currentPosition);
    }

    private Point MoveInRandomDiagonal(SnakeMage snakeMage, Point start)
    {
        var directions = GetAvailableDirections(snakeMage.Direction);

        foreach (var (dy, dx) in directions)
        {
            Point newPosition = new(start.Y + dy, start.X + dx);
            if (IsMoveAllowed(newPosition))
            {
                return newPosition;
            }
        }
        return start;
    }

    private static IEnumerable<(int dy, int dx)> GetAvailableDirections(Direction previousDirection)
    {
        var directions = previousDirection == Direction.None
            ? Diagonals.Where(pair => pair.Key != previousDirection).Select(pair => pair.Value)
            : Diagonals.Values;

        return directions.OrderBy(_ => Randomizer.Next());
    }
}
