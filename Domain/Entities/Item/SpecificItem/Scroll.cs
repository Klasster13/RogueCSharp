using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Scroll : Item
{
    public AttributeType Attribute { get; private set; }
    public int Bonus { get; set; }
    public override string Name => $"+{Bonus} {Attribute} scroll";

    public Scroll(Point pos, AttributeType? value = null, int bonus = 0) : base(pos, MapSymbol.Scroll, ItemType.Scroll)
    {
        Attribute = value ?? GetRandomAttribute();
        Bonus = bonus >= ItemOptions.ScrollMinBuff && bonus <= ItemOptions.ScrollMaxBuff
            ? bonus
            : Randomizer.Next(ItemOptions.ScrollMinBuff, ItemOptions.ScrollMaxBuff + 1);
    }


    private static AttributeType GetRandomAttribute()
    {
        var values = Enum.GetValues<AttributeType>();
        var attribute = values[Randomizer.Next(values.Length)];

        return attribute;
    }
}
