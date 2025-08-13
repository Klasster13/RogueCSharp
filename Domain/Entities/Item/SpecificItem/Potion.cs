using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Potion : Item
{
    public AttributeType Attribute { get; private set; }
    public int Bonus { get; set; }
    public int Time { get; set; }
    public override string Name => $"+{Bonus} {Attribute} potion ({Time} turns)";

    public Potion(Point pos, AttributeType? attribute = null, int bonus = 0, int time = 0) : base(pos, MapSymbol.Potion, ItemType.Potion)
    {
        Attribute = attribute ?? GetRandomAttribute();

        Bonus = bonus >= ItemOptions.PotionMinBuff && bonus <= ItemOptions.PotionMaxBuff
            ? bonus
            : Randomizer.Next(ItemOptions.PotionMinBuff, ItemOptions.PotionMaxBuff);

        Time = time >= ItemOptions.PotionMinTime && time <= ItemOptions.PotionMaxTime
            ? time
            : Randomizer.Next(ItemOptions.PotionMinTime, ItemOptions.PotionMaxTime);

        AttributeType GetRandomAttribute()
        {
            var values = Enum.GetValues<AttributeType>();
            var attribute = values[Randomizer.Next(values.Length)];

            return attribute;
        }
    }
}