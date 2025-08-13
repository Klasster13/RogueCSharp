using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;

public class BasicFighterBuilder : BasicObjectBuilder
{
    protected EnemyType _enemyType = EnemyType.Zombie;

    public BasicFighterBuilder SetType(EnemyType value)
    {
        _enemyType = value;
        return this;
    }

    public override Fighter Build()
    {
        return _enemyType switch
        {
            EnemyType.Vampire => new Vampire(_pos),
            EnemyType.Ghost => new Ghost(_pos),
            EnemyType.Ogre => new Ogre(_pos),
            EnemyType.SnakeMage => new SnakeMage(_pos),
            EnemyType.Mimic => new Mimic(_pos),
            _ => new Zombie(_pos)
        };
    }
}
