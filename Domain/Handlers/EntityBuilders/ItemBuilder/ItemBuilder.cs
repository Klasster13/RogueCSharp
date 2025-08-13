using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Handlers.EntityBuilders;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder;

public class ItemBuilder : BasicObjectBuilder
{
    protected ItemType _itemType = ItemType.Treasure;

    public ItemBuilder SetType(ItemType value) { _itemType = value; return this; }

    public override Item Build()
    {
        return _itemType switch
        {
            ItemType.Food => new Food(_pos),
            ItemType.Potion => new Potion(_pos),
            ItemType.Scroll => new Scroll(_pos),
            ItemType.Weapon => new Weapon(_pos),
            ItemType.Key => new Key(_pos),
            _ => new Treasure(_pos)
        };
    }
}


