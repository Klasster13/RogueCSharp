using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class MimicMovementStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    public override Point Move(Fighter fighter, Point topLeft, Point topRight, Point target)
    {
        if (fighter is not Mimic mimic) return fighter.Point;

        var currentPosition = mimic.Point;
        bool isChasing = CalculateDistance(currentPosition, target) <= mimic.AggroRange;

        if (isChasing)
        {
            var newPosition = ChasingMovement(currentPosition, target);
            if (newPosition != currentPosition)
            {
                return newPosition;
            }
        }

        if (mimic.IsRevealed)
        {
            return MoveInRandomDirection(currentPosition);
        }

        return mimic.Point;
    }
}
