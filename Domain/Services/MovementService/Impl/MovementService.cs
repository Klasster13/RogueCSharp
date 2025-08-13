using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MovementService.MovementStrategy;
using Rogue.Domain.Services.MovementService.MovementStrategy.Impl;

namespace Rogue.Domain.Services.MovementService.Impl;

public class MovementService(IMapService mapService) : IMovementService
{
    protected readonly IMapService _mapService = mapService;


    private IMovementStrategy GetMovementStrategy(Fighter fighter)
    {
        return fighter switch
        {
            Hero => new HeroMoveStrategy(_mapService),
            Ghost => new GhostMoveStrategy(_mapService),
            Vampire => new VampireMovementStrategy(_mapService),
            Ogre => new OgreMovementStrategy(_mapService),
            SnakeMage => new SnakeMageMovementStrategy(_mapService),
            Mimic => new MimicMovementStrategy(_mapService),
            _ => new BaseMovementStrategy(_mapService)
        };
    }

    public Point Move(Fighter fighter, Point topLeft, Point botRight, Point target)
    {
        return GetMovementStrategy(fighter).Move(fighter, topLeft, botRight, target);
    }
}
