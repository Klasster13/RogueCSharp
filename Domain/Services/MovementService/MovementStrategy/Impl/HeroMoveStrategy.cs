using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Services.MapService;

namespace Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

public class HeroMoveStrategy(IMapService mapService) : BaseMovementStrategy(mapService)
{
    private readonly IMapService _mapService = mapService;

    public override Point Move(Fighter fighter, Point topLeft, Point topRight, Point target)
    {
        if (fighter is not Hero) return fighter.Point;
        return CommonBlockingSymbols.Contains(_mapService.GetMapSymbol(target)) ? fighter.Point : target;
    }
}
