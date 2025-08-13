using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;

namespace Rogue.Domain.Services.MovementService;

public interface IMovementService
{
    public abstract Point Move(Fighter fighter, Point topLeft, Point botRight, Point target);
}
