using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;

public class Ghost : Enemy
{
    private const int _chanceToBecomeInvisible = 30;
    public int InvisibleTime { get; set; } = 0;
    public bool IsInvisible { get; set; } = false;

    public override int Dexterity
    {
        get
        {
            Symbol = MapSymbol.Ghost;
            return base.Dexterity;
        }
        set => base.Dexterity = value;
    }

    public Ghost(Point pos,
        int health = 0,
        int strenght = 0,
        int dexterity = 0,
        int speed = EnemyOptions.Speed.Low,
        int aggroRange = EnemyOptions.AggroRange.Low)
        : base(pos, MapSymbol.Ghost, EnemyType.Ghost)
    {
        Health = health > 0 ? health : EnemyOptions.Health.Low;
        MaxHP = Health;
        Strength = strenght > 0 ? strenght : EnemyOptions.Strength.Low;
        Dexterity = dexterity > 0 ? dexterity : EnemyOptions.Dexterity.High;
        Speed = speed > 0 ? speed : EnemyOptions.Speed.Low;
        AggroRange = aggroRange > 0 ? aggroRange : EnemyOptions.AggroRange.Low;
    }

    public void CheckVisibility()
    {
        if (IsInvisible)
        {
            InvisibleTime--;
            if (InvisibleTime <= 0)
            {
                IsInvisible = false;
                Symbol = MapSymbol.Ghost;
            }
            return;
        }

        var res = _chanceToBecomeInvisible >= Randomizer.Next(100);
        if (res)
        {
            InvisibleTime = 10;
            IsInvisible = true;
            Symbol = MapSymbol.RoomFloor;
        }
    }
}
