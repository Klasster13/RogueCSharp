using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;

public class SnakeMage : Enemy
{
    private Direction _direction = Direction.None;
    public static readonly Direction[] allowedDirections = [Direction.TopLeft, Direction.TopRight, Direction.BottomRight, Direction.BottomLeft];
    public Direction Direction
    {
        get => _direction;
        set
        {
            if (value == _direction) return;
            else if (allowedDirections.Contains(value)) _direction = value;
            else
            {
                throw new ArgumentOutOfRangeException($"Not supported direction {value}. SnakeMage can only move by diagonals.");
            }
        }
    }

    public SnakeMage(Point pos,
        int health = 0,
        int strenght = 0,
        int dexterity = 0,
        int speed = EnemyOptions.Speed.Low,
        int aggroRange = EnemyOptions.AggroRange.Low)
        : base(pos, MapSymbol.SnakeMage, EnemyType.SnakeMage)
    {
        Health = (health > 0) ? health : EnemyOptions.Health.Low;
        MaxHP = Health;
        Strength = (strenght > 0) ? strenght : EnemyOptions.Strength.Low;
        Dexterity = (dexterity > 0) ? dexterity : EnemyOptions.Dexterity.High;
        Speed = (speed > 0) ? speed : EnemyOptions.Speed.Low;
        AggroRange = (aggroRange > 0) ? aggroRange : EnemyOptions.AggroRange.High;
    }
}
