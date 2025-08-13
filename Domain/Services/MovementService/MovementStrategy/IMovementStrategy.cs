using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;

namespace Rogue.Domain.Services.MovementService.MovementStrategy;

public interface IMovementStrategy
{
    public abstract Point Move(Fighter fighter, Point topLeft, Point botRight, Point target);
}
