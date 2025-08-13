using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Food : Item
{
    public FoodType FoodType { get; private set; }
    public int BonusHP { get; set; }

    public override string Name => $"{FoodType} (+{BonusHP} HP)";

    public Food(Point pos, FoodType? type = null) : base(pos, MapSymbol.Food, ItemType.Food)
    {
        FoodType = type ?? GetRandomFoodType();
        BonusHP = (int)FoodType;

        static FoodType GetRandomFoodType()
        {
            var values = Enum.GetValues<FoodType>();
            var attribute = values[Randomizer.Next(values.Length)];
            return attribute;
        }
    }
}
