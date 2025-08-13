using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;

public class Ogre : Enemy
{
    public override int Strength
    {
        get
        {
            IsSleeping = true;
            GuaranteedAttack = true;
            return base.Strength;
        }
        set => base.Strength = value;
    }


    public Ogre(Point pos,
        int health = 0,
        int strenght = 0,
        int dexterity = 0,
        int speed = EnemyOptions.Speed.Low,
        int aggroRange = EnemyOptions.AggroRange.Low)
        : base(pos, MapSymbol.Ogre, EnemyType.Ogre)
    {
        Health = (health > 0) ? health : EnemyOptions.Health.High;
        MaxHP = Health;
        Strength = (strenght > 0) ? strenght : EnemyOptions.Strength.High;
        Dexterity = (dexterity > 0) ? dexterity : EnemyOptions.Dexterity.Low;
        Speed = (speed > 0) ? speed : EnemyOptions.Speed.Low;
        AggroRange = (aggroRange > 0) ? aggroRange : EnemyOptions.AggroRange.Medium;
    }
}
