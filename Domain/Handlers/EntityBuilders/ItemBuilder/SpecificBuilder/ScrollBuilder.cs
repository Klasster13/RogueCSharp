using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder.SpecificBuilder;

public class ScrollBuilder : ItemBuilder
{
    protected AttributeType _attribute;
    protected int _bonus;

    public ScrollBuilder SetAttribute(AttributeType value) { _attribute = value; return this; }
    public ScrollBuilder SetBonus(int value) { _bonus = value; return this; }
    public override Scroll Build() { return new Scroll(_pos, _attribute, _bonus); }
}
