using Rogue.Common.Enums;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options;

namespace Rogue.Domain.Entities.Fighter.Hero;

public class Hero : Fighter
{
    public bool IsFullHealth => Health >= MaxHP;
    public override string Name => "You";
    public int StrengthWithWeapon
    {
        get => Strength + (Weapon?.Strength ?? 0);
    }
    public Weapon? Weapon { get; set; } = null;
    public Weapon? PreviousWeapon { get; set; } = null;
    public int Level { get; set; }
    public int Experience { get; set; }

    public Hero(Point pos,
        int maxHealth = PlayerOptions.StartMaxHP,
        int health = PlayerOptions.StartMaxHP,
        int strenght = PlayerOptions.StartStr,
        int dexterity = PlayerOptions.StartDex,
        int speed = PlayerOptions.Speed,
        int experience = 0,
        int level = 1,
        Weapon? weapon = null)
        : base(pos, MapSymbol.Hero)
    {
        Health = health > 0 ? health : PlayerOptions.StartMaxHP;
        MaxHP = maxHealth > 0 ? maxHealth : PlayerOptions.StartMaxHP;
        Strength = strenght > 0 ? strenght : PlayerOptions.StartStr;
        Dexterity = dexterity > 0 ? dexterity : PlayerOptions.StartDex;
        Speed = speed > 0 ? speed : PlayerOptions.Speed;
        Experience = experience > 0 ? experience : 0;
        Level = level > 1 ? level : 1;
        Weapon = weapon;
    }

    public override void TakeDamage(int healthDamage, int maxHealthDamage = 0)
    {
        MaxHP = (MaxHP - maxHealthDamage < PlayerOptions.MinHP) ? PlayerOptions.MinHP : MaxHP - maxHealthDamage;
        base.TakeDamage(healthDamage, 0);
    }

    public void RestoreHealth(int value) => Health = Math.Min(MaxHP, Health + value);
}
