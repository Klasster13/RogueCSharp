using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder;

public class ItemBuilderWithDifficulty : ItemBuilder
{
    protected float _difficultyFactor = BalanceOptions.BaseDifficulty;

    public ItemBuilderWithDifficulty SetDifficultyFactor(float factor)
    {
        _difficultyFactor = Math.Clamp(factor,
                BalanceOptions.MinDifficulty,
                BalanceOptions.MaxDifficulty);
        return this;
    }

    public override Item Build()
    {
        var mult = _difficultyFactor >= 1.0
            ? 2 - _difficultyFactor
            : 1 + (1 - _difficultyFactor);

        float bonus;
        switch (_itemType)
        {
            case ItemType.Food:
                Food food = new(_pos);
                bonus = Math.Max(1, food.BonusHP * mult);
                food.BonusHP = (int)bonus;
                return food;
            case ItemType.Potion:
                Potion potion = new(_pos);
                bonus = Math.Max(1, potion.Bonus * mult);
                potion.Bonus = (int)bonus;
                bonus = Math.Max(1, potion.Time * mult);
                potion.Time = (int)bonus;
                return potion;
            case ItemType.Scroll:
                Scroll scroll = new(_pos);
                bonus = Math.Max(1, scroll.Bonus * mult);
                scroll.Bonus = (int)bonus;
                return scroll;
            case ItemType.Weapon:
                Weapon weapon = new(_pos);
                bonus = Math.Max(1, weapon.Strength * mult);
                weapon.Strength = (int)bonus;
                return weapon;
            default:
                Treasure treasure = new(_pos);
                bonus = Math.Max(1, treasure.Value * mult);
                treasure.Value = (int)bonus;
                return treasure;
        }
    }
}
