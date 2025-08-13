using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;

public abstract class CustomFighterBuilder : BasicFighterBuilder
{
    protected int _health = EnemyOptions.Health.Low;
    protected int _strength = EnemyOptions.Strength.Low;
    protected int _dexterity = EnemyOptions.Dexterity.Low;
    protected int _speed = EnemyOptions.Speed.Low;
    protected int _aggroRange = EnemyOptions.AggroRange.Low;

    public CustomFighterBuilder SetHealth(int value) { _health = value; return this; }
    public CustomFighterBuilder SetStrength(int value) { _strength = value; return this; }
    public CustomFighterBuilder SetDexterity(int value) { _dexterity = value; return this; }
    public CustomFighterBuilder SetSpeed(int value) { _speed = value; return this; }
    public CustomFighterBuilder SetAggroRange(int value) { _aggroRange = value; return this; }

    public override Fighter Build()
    {
        return _enemyType switch
        {
            EnemyType.Vampire => new Vampire(_pos, _health, _strength, _dexterity, _speed, _aggroRange),
            EnemyType.Ghost => new Ghost(_pos, _health, _strength, _dexterity, _speed, _aggroRange),
            EnemyType.Ogre => new Ogre(_pos, _health, _strength, _dexterity, _speed, _aggroRange),
            EnemyType.SnakeMage => new SnakeMage(_pos, _health, _strength, _dexterity, _speed, _aggroRange),
            EnemyType.Mimic => new Mimic(_pos, _health, _strength, _dexterity, _speed, _aggroRange),
            _ => new Zombie(_pos, _health, _strength, _dexterity, _speed, _aggroRange)
        };
    }
}
