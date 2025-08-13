using Rogue.Common.Enums;
using Rogue.DataLayer.Models;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.StatisticService;
using Rogue.Domain.Services.UpdateService;

namespace Rogue.Domain.Services.PlayerService.Impl;

public class PlayerService(
    IMessageService messageService,
    IUpdateService updateService,
    IStatisticService statisticService) : IPlayerService
{
    private readonly IMessageService _messageService = messageService;
    private readonly IUpdateService _updateService = updateService;
    private readonly IStatisticService _statisticService = statisticService;

    private Hero _hero = new(Point.Base);
    private Backpack _backpack = new();
    private Potion? CurrentBuff = null;

    public bool IsAlive() => _hero.IsAlive;
    public Hero GetHero() => _hero;
    public void SetHeroPos(Point pos) => _hero.Point = pos;
    public Point GetHeroPos() => _hero.Point;
    public ItemType GetSelectedItemsType() => _backpack.SelectedType;
    public bool IsSleeping() => _hero.IsSleeping;
    public void SetSleep(bool value) => _hero.IsSleeping = value;
    public bool IsHasTheKey(MapColor color) => _backpack.Items[ItemType.Key].Any(Key => color.Equals(((Key)Key).Color));
    public void AddGold(int value)
    {
        _backpack.Gold += value;
        _statisticService.IncreaseGold(value);
    }

    public void AddExp(int value)
    {
        _hero.Experience += value;
        if (_hero.Experience >= _hero.Level * 10)
        {
            _hero.Level++;
            _hero.Strength += 1;
            _hero.MaxHP += 1;
            _hero.Health = _hero.MaxHP;
            _statisticService.IncreasePlayerLevel();
        }
    }

    public int GetGold() => _backpack.Gold;
    public (int, int) GetHealth() => (_hero.Health, _hero.MaxHP);
    public (int, int) GetStrength() => (_hero.Strength, _hero.StrengthWithWeapon);
    public (int, int) GetExperience() => (_hero.Level, _hero.Experience);
    public void RemoveKeysFromBackpack() => _backpack.Items[ItemType.Key].Clear();

    public string[] GetInventory()
    {
        var itemList = _backpack.GetInventory();
        if (_backpack.SelectedType == ItemType.Weapon && _hero.Weapon is not null)
        {
            List<string> res = [];
            foreach (var item in itemList)
            {
                res.Add(item == _hero.Weapon ? item.Name + " <-" : item.Name);
            }
            return [.. res];
        }
        return [.. itemList.Select(item => item.Name)];
    }


    public void StopGame()
    {
        _hero = new(Point.Base);
        _backpack = new();
    }

    public bool IsThereAnyItems(ItemType type)
    {
        _backpack.SelectedType = type;
        return _backpack.Items.TryGetValue(type, out var items) && items?.Count > 0;
    }


    public void CheckBuff()
    {
        if (CurrentBuff == null) { return; }

        if (--CurrentBuff.Time > 0) { return; }

        switch (CurrentBuff.Attribute)
        {
            case AttributeType.MaxHP:
                _hero.MaxHP = Math.Max(1, _hero.MaxHP - CurrentBuff.Bonus);
                _hero.Health = Math.Max(1, _hero.Health - CurrentBuff.Bonus);
                _updateService.Update(UpdateType.UpdateHP);
                break;
            case AttributeType.Strength:
                _hero.Strength -= CurrentBuff.Bonus;
                _updateService.Update(UpdateType.UpdateStr);
                break;
            case AttributeType.Dexterity:
                _hero.Dexterity -= CurrentBuff.Bonus;
                break;
        }
        CurrentBuff = null;
        _messageService.UpdateMessage(StatusMessage.BuffTimeIsUp, true);
        _messageService.DeleteMessage();
    }


    public bool TryAddItem(Item item)
    {
        if (item is Treasure treasure)
        {
            AddGold(treasure.Value);
            _messageService.UpdateMessage($"{StatusMessage.Found} {item.Name} {StatusMessage.FoundGold}", false);
            _updateService.Update(UpdateType.UpdateGold);
            AddGold(treasure.Value);
            return true;
        }
        else if (_backpack.Items.TryGetValue(item.ItemType, out List<Item>? itemList) && itemList.Count < GameOptions.maxItemsOfOneType)
        {
            itemList.Add(item);
            _messageService.UpdateMessage($"{StatusMessage.ItemFound} {item.Name}", false);
            return true;
        }
        _messageService.UpdateMessage($"{StatusMessage.CantCarryMore} {item.ItemType.ToString().ToLower()}{((item.ItemType == ItemType.Food) ? "" : "s")}.", false);
        return false;
    }


    public bool TryUseItem(int index)
    {
        int minIndex = 0;
        if (_backpack.SelectedType == ItemType.Weapon)
        {
            minIndex--;
        }

        if (index < minIndex || index >= _backpack.Items[_backpack.SelectedType].Count)
        {
            _messageService.UpdateMessage(StatusMessage.NoSuchItem, false);
            return false;
        }

        return _backpack.SelectedType switch
        {
            ItemType.Food => UseFood(index),
            ItemType.Potion => UsePotion(index),
            ItemType.Scroll => UseScroll(index),
            ItemType.Weapon => UseWeapon(index),
            _ => false
        };
    }

    private bool UseFood(int index)
    {
        if (_hero.IsFullHealth)
        {
            _messageService.UpdateMessage($"{StatusMessage.FullHealth}", false);
            return false;
        }
        Food food = (Food)_backpack.Items[ItemType.Food][index];
        _statisticService.IncreaseFoodEaten();
        _hero.RestoreHealth(food.BonusHP);
        _backpack.RemoveItem(food);
        _messageService.UpdateMessage($"{StatusMessage.ItemUsed} {food.Name}", false);
        _updateService.Update(UpdateType.UpdateHP);
        return true;
    }

    private bool UsePotion(int index)
    {
        Potion potion = (Potion)_backpack.Items[ItemType.Potion][index];
        CurrentBuff = potion;
        switch (potion.Attribute)
        {
            case AttributeType.MaxHP:
                _hero.MaxHP += potion.Bonus;
                _hero.Health += potion.Bonus;
                _updateService.Update(UpdateType.UpdateHP);
                break;
            case AttributeType.Strength:
                _hero.Strength += potion.Bonus;
                _updateService.Update(UpdateType.UpdateStr);
                break;
            case AttributeType.Dexterity:
                _hero.Dexterity += potion.Bonus; break;
        }
        _statisticService.IncreasePotionsDrunk();
        _backpack.RemoveItem(potion);
        _messageService.UpdateMessage($"{StatusMessage.ItemUsed} {potion.Name}", false);
        return true;
    }

    private bool UseScroll(int index)
    {
        Scroll scroll = (Scroll)_backpack.Items[ItemType.Scroll][index];
        switch (scroll.Attribute)
        {
            case AttributeType.MaxHP:
                _hero.MaxHP += scroll.Bonus;
                _hero.Health += scroll.Bonus;
                _updateService.Update(UpdateType.UpdateHP);
                break;
            case AttributeType.Strength:
                _hero.Strength += scroll.Bonus;
                _updateService.Update(UpdateType.UpdateStr);
                break;
            case AttributeType.Dexterity:
                _hero.Dexterity += scroll.Bonus; break;
        }
        _statisticService.IncreaseScrollsUsed();
        _backpack.RemoveItem(scroll);
        _messageService.UpdateMessage($"{StatusMessage.ItemUsed} {scroll.Name}", false);
        return true;
    }

    private bool UseWeapon(int index)
    {
        if (index == -1)
        {
            _hero.Weapon = null;
            _updateService.Update(UpdateType.UpdateStr);
            _messageService.UpdateMessage(StatusMessage.WeaponRemoved, false);
            return false;
        }

        Weapon weapon = (Weapon)_backpack.Items[ItemType.Weapon][index];

        if (weapon == _hero.Weapon)
        {
            _messageService.UpdateMessage(StatusMessage.SameWeapon, false);
            return false;
        }
        _hero.PreviousWeapon = _hero.Weapon;
        _backpack.RemoveItem(_hero.PreviousWeapon!);
        _hero.Weapon = weapon;
        _updateService.Update(UpdateType.UpdateStr);
        _messageService.UpdateMessage($"{StatusMessage.WeaponEquiped} {weapon.Name}", false);
        return true;
    }


    public PlayerData GetPlayerDataForSave()
    {
        var playerData = new PlayerData
        {
            Position = _hero.Point,
            CurrentHP = _hero.Health,
            MaxHP = _hero.MaxHP,
            Strength = _hero.Strength,
            Dexterity = _hero.Dexterity,
            EquipedWeaponIndex = _hero.Weapon is not null ? _backpack.Items[ItemType.Weapon].IndexOf(_hero.Weapon!) : -1,
            Experience = _hero.Experience,
            Level = _hero.Level,
            Inventory = _backpack.Items.SelectMany(kvp => kvp.Value).Select(item => ConvertItemToItemData(item)).ToList(),
            StatusEffect = (CurrentBuff is not null)
                            ? $"PotionBuff:{CurrentBuff.Attribute}:{CurrentBuff.Bonus}:{CurrentBuff.Time}"
                            : null
        };
        return playerData;
    }


    private static ItemData ConvertItemToItemData(Item item)
    {
        var itemData = new ItemData
        {
            Name = item.Name,
            Type = item.ItemType,
            Position = null,
            Value = null,
            Attribute = null
        };

        switch (item)
        {
            case Food food:
                itemData.Value = food.BonusHP;
                itemData.Attribute = food.FoodType.ToString();
                break;
            case Potion potion:
                itemData.Value = potion.Bonus;
                itemData.Attribute = $"{potion.Attribute}:{potion.Time}";
                break;
            case Scroll scroll:
                itemData.Value = scroll.Bonus;
                itemData.Attribute = scroll.Attribute.ToString();
                break;
            case Weapon weapon:
                var nameParts = weapon.Name.Split([' '], 2);
                itemData.Name = nameParts.Length > 1 ? nameParts[1] : weapon.Name;
                itemData.Value = weapon.Strength;
                break;
            case Key key: itemData.Attribute = key.Color.ToString(); break;
        }

        return itemData;
    }

    public bool RestoreFromSave(PlayerData playerData)
    {
        try
        {
            if (playerData == null)
            {
                throw new ArgumentException("RestoreFromSave failed: PlayerData is null");
            }

            _hero = new Hero(playerData.Position);
            _backpack = new Backpack();
            CurrentBuff = null;

            _hero.Health = playerData.CurrentHP;
            _hero.MaxHP = playerData.MaxHP;
            _hero.Strength = playerData.Strength;
            _hero.Experience = playerData.Experience;
            _hero.Level = playerData.Level;

            _backpack.Gold = playerData.Gold;

            // Restore inventory items
            if (playerData.Inventory != null)
            {
                foreach (var itemData in playerData.Inventory)
                {
                    var item = CreateItemFromItemData(itemData);
                    if (item != null)
                    {
                        _backpack.Items.TryGetValue(item.ItemType, out var items);
                        items?.Add(item);
                    }
                }
            }

            // Equip the weapon
            if (playerData.EquipedWeaponIndex >= 0)
            {
                int index = playerData.EquipedWeaponIndex;

                if (_backpack.Items.TryGetValue(ItemType.Weapon, out var weaponsList)
                    && weaponsList is not null
                    && index < weaponsList.Count)
                {
                    var item = weaponsList[index];
                    if (item is Weapon weapon) { _hero.Weapon = weapon; }
                }
            }

            // Restore any active status effects (Potion Buffs)
            if (playerData.StatusEffect != null)
            {
                var effect = playerData.StatusEffect;
                if (effect.StartsWith("PotionBuff:"))
                {
                    var parts = effect.Split(':');
                    if (parts.Length >= 4 &&
                        Enum.TryParse<AttributeType>(parts[1], out var attribute) &&
                        int.TryParse(parts[2], out var bonus) &&
                        int.TryParse(parts[3], out var time))
                    {
                        // Use Point.Base as potions in inventory/buffs don't have a map position
                        CurrentBuff = new Potion(Point.Base, attribute, bonus, time);

                        // Re-apply the buff effect immediately
                        switch (attribute)
                        {
                            case AttributeType.MaxHP:
                                _hero.MaxHP += bonus;
                                _hero.Health += bonus;
                                break;
                            case AttributeType.Strength:
                                _hero.Strength += bonus;
                                break;
                            case AttributeType.Dexterity:
                                _hero.Dexterity += bonus;
                                break;
                        }
                    }
                }
            }

            // Notify UI components to update with new player state
            _updateService.Update(UpdateType.UpdateHP);
            _updateService.Update(UpdateType.UpdateStr);
            _updateService.Update(UpdateType.UpdateExp);
            _updateService.Update(UpdateType.UpdateGold);

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error restoring player state: {ex.Message}");
        }
    }

    private static Item? CreateItemFromItemData(ItemData itemData)
    {
        Item? item = null;
        Point defaultPos = Point.Base; // Items in inventory don't have a position

        switch (itemData.Type)
        {
            case ItemType.Food:
                if (itemData.Attribute != null && Enum.TryParse<FoodType>(itemData.Attribute, out var foodType))
                {
                    // Create food using the restored FoodType enum
                    item = new Food(defaultPos, foodType);
                }
                else
                {
                    // Handle error or default case if FoodType couldn't be parsed
                    item = new Food(defaultPos); // Fallback to default food
                }
                break;

            case ItemType.Potion:
                if (itemData.Value.HasValue && itemData.Attribute != null)
                {
                    var parts = itemData.Attribute.Split(':');
                    if (parts.Length >= 2 &&
                        Enum.TryParse<AttributeType>(parts[0], out var attribute) &&
                        int.TryParse(parts[1], out var time))
                    {
                        // Create a potion with the saved attributes
                        var potion = new Potion(defaultPos, attribute, itemData.Value.Value, time);
                        item = potion;
                    }
                }
                break;

            case ItemType.Scroll:
                if (itemData.Value.HasValue && itemData.Attribute != null)
                {
                    if (Enum.TryParse<AttributeType>(itemData.Attribute, out var attribute))
                    {
                        item = new Scroll(defaultPos, attribute, itemData.Value.Value);
                    }
                }
                break;

            case ItemType.Weapon:
                if (itemData.Value.HasValue)
                {
                    // Create weapon with default position and strength value
                    item = new Weapon(defaultPos, null, itemData.Name, itemData.Value.Value);
                }
                break;

            case ItemType.Key:
                if (itemData.Attribute != null)
                {
                    if (Enum.TryParse<MapColor>(itemData.Attribute, out var color))
                    {
                        item = new Key(defaultPos, color);
                    }
                }
                break;

            case ItemType.Treasure:
                if (itemData.Value.HasValue)
                {
                    // Treasure is immediately converted to gold when picked up, 
                    // so we shouldn't normally find it in saved inventory.
                    throw new Exception("Warning: Treasure found in saved inventory data. This should not happen.");
                }
                break;
            default:
                throw new NotSupportedException($"Error. Was found not supported item type {itemData.Type}");
        }

        return item;
    }


}
