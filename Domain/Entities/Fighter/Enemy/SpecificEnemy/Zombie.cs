using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;

public class Zombie : Enemy
{
    public Zombie(Point pos,
        int health = 0,
        int strenght = 0,
        int dexterity = 0,
        int speed = EnemyOptions.Speed.Low,
        int aggroRange = EnemyOptions.AggroRange.Low)
        : base(pos, MapSymbol.Zombie, EnemyType.Zombie)
    {
        Health = (health > 0) ? health : EnemyOptions.Health.Low;
        MaxHP = Health;
        Strength = (strenght > 0) ? strenght : EnemyOptions.Strength.Medium;
        Dexterity = (dexterity > 0) ? dexterity : EnemyOptions.Dexterity.Low;
        Speed = (speed > 0) ? speed : EnemyOptions.Speed.Low;
        AggroRange = (aggroRange > 0) ? aggroRange : EnemyOptions.AggroRange.Low;
    }
}
