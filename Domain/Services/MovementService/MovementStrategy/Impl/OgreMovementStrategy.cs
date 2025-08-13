using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class OgreMovementStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    public override Point Move(Fighter fighter, Point topLeft, Point topRight, Point target)
    {
        if (fighter is not Ogre orge) return fighter.Point;

        var currentPosition = orge.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= orge.AggroRange;

        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }

        var firstMove = MoveInRandomDirection(currentPosition);
        if (firstMove == target || firstMove == currentPosition) return firstMove;

        foreach (var _ in Directions)
        {
            var secondMove = MoveInRandomDirection(firstMove);
            if (secondMove == target) return secondMove;
            if (secondMove != firstMove) return secondMove;
        }

        return firstMove;
    }
}
