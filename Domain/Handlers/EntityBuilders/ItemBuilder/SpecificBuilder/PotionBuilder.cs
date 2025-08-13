using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder.SpecificBuilder;

public class PotionBuilder : ItemBuilder
{
    protected AttributeType _attribute;
    protected int _bonus;
    protected int _time;

    public PotionBuilder SetAttribute(AttributeType value) { _attribute = value; return this; }
    public PotionBuilder SetBonus(int value) { _bonus = value; return this; }
    public PotionBuilder SetTime(int value) { _time = value; return this; }
    public override Potion Build() { return new Potion(_pos, _attribute, _bonus, _time); }
}
