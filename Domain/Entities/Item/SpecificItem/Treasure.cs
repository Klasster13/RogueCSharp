using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Treasure : Item
{
    public int Value { get; set; }
    public override string Name => $"{Value} gold";

    public Treasure(Point pos, int value = 0) : base(pos, MapSymbol.Treasure, ItemType.Treasure)
    {
        Value = value >= ItemOptions.TreasureMinValue && value <= ItemOptions.TreasureMaxValue
            ? value
            : Randomizer.Next(ItemOptions.TreasureMinValue, ItemOptions.TreasureMaxValue + 1);
    }
}
