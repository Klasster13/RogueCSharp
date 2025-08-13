using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder.SpecificBuilder;

public class FoodBuilder : ItemBuilder
{
    protected FoodType _type;

    public FoodBuilder SetType(FoodType value) { _type = value; return this; }
    public override Food Build() { return new Food(_pos, _type); }
}
