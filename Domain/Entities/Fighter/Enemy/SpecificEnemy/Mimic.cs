
using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;

public class Mimic : Enemy
{
    private static readonly List<MapSymbol> PossibleItemsToMimic = [MapSymbol.Food, MapSymbol.Potion, MapSymbol.Scroll, MapSymbol.Weapon, MapSymbol.Treasure];
    public bool IsRevealed { get; set; } = false;

    public override int Dexterity
    {
        get
        {
            IsRevealed = true;
            AggroRange = EnemyOptions.AggroRange.Low;
            Symbol = MapSymbol.Mimic;
            return base.Dexterity;
        }
        set => base.Dexterity = value;
    }

    public Mimic(Point pos,
        int health = 0,
        int strenght = 0,
        int dexterity = 0,
        int speed = EnemyOptions.Speed.Low,
        int aggroRange = 0,
        MapSymbol mapSymbol = MapSymbol.Unknown)
        : base(pos, MapSymbol.Mimic, EnemyType.Mimic)
    {
        Health = (health > 0) ? health : EnemyOptions.Health.High;
        MaxHP = Health;
        Strength = (strenght > 0) ? strenght : EnemyOptions.Strength.Low;
        Dexterity = (dexterity > 0) ? dexterity : EnemyOptions.Dexterity.High;
        Speed = (speed > 0) ? speed : EnemyOptions.Speed.Low;
        AggroRange = (aggroRange > 0) ? aggroRange : 0;
        Symbol = (mapSymbol == MapSymbol.Unknown) ? GetRandomItemSymbol() : mapSymbol;


        static MapSymbol GetRandomItemSymbol() => PossibleItemsToMimic[Randomizer.Next(PossibleItemsToMimic.Count)];
    }
}
