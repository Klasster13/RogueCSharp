using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities;

public class Backpack
{
    private ItemType _itemType;
    public ItemType SelectedType
    {
        get => _itemType;
        set
        {
            if (Items.ContainsKey(value))
            {
                _itemType = value;
            }
        }
    }

    public int Gold { get; set; }
    public Dictionary<ItemType, List<Item.Item>> Items { get; set; }

    public Backpack()
    {
        Gold = 0;
        Items = new Dictionary<ItemType, List<Item.Item>>()
        {
            {ItemType.Food, new List<Item.Item>(GameOptions.maxItemsOfOneType)},
            {ItemType.Potion, new List<Item.Item>(GameOptions.maxItemsOfOneType)},
            {ItemType.Scroll, new List<Item.Item>(GameOptions.maxItemsOfOneType)},
            {ItemType.Weapon, new List<Item.Item>(GameOptions.maxItemsOfOneType)},
            {ItemType.Key, new List<Item.Item>(GameOptions.maxItemsOfOneType)}
        };
        SelectedType = ItemType.Food;
    }

    public List<Item.Item> GetInventory() => Items.GetValueOrDefault(SelectedType) ?? [];

    public void RemoveItem(Item.Item item) => Items[_itemType].Remove(item);
}
