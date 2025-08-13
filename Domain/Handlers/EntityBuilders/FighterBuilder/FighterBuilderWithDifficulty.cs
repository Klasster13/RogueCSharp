using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Entities.Fighter.Enemy;

namespace Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;

public class FighterBuilderWithDifficulty : BasicFighterBuilder
{
    protected float _difficultyFactor = BalanceOptions.BaseDifficulty;

    public FighterBuilderWithDifficulty SetDifficultyFactor(float factor)
    {
        _difficultyFactor = Math.Clamp(factor,
                BalanceOptions.MinDifficulty,
                BalanceOptions.MaxDifficulty);
        return this;
    }

    public override Enemy Build()
    {
        Enemy enemy = _enemyType switch
        {
            EnemyType.Vampire => new Vampire(_pos),
            EnemyType.Ghost => new Ghost(_pos),
            EnemyType.Ogre => new Ogre(_pos),
            EnemyType.SnakeMage => new SnakeMage(_pos),
            EnemyType.Mimic => new Mimic(_pos),
            _ => new Zombie(_pos)
        };

        enemy.AggroRange = (int)Math.Max(1, enemy.AggroRange * _difficultyFactor);
        enemy.MaxHP = (int)Math.Max(1, enemy.MaxHP * _difficultyFactor);
        enemy.Health = enemy.MaxHP;
        enemy.Strength = (int)Math.Max(1, enemy.Strength * _difficultyFactor);
        enemy.Dexterity = (int)Math.Max(1, enemy.Dexterity * _difficultyFactor);

        return enemy;
    }
}
