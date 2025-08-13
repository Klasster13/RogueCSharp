using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class VampireMovementStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    public override Point Move(Fighter fighter, Point topLeft, Point botRight, Point target)
    {
        if (fighter is not Vampire vampire) return fighter.Point;

        var currentPosition = vampire.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= vampire.AggroRange;

        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }
        vampire.GuaranteedDodge = true;

        return MoveInRandomDirection(currentPosition);
    }
}
