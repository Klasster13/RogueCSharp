using Rogue.Common.Enums;
using Rogue.DataLayer.Models;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Services.PlayerService;

public interface IPlayerService
{
    public bool IsAlive();
    public Hero GetHero();
    public void SetHeroPos(Point pos);
    public Point GetHeroPos();
    public string[] GetInventory();
    public bool IsThereAnyItems(ItemType type);
    public ItemType GetSelectedItemsType();
    public bool IsSleeping();
    public void SetSleep(bool value);
    public bool IsHasTheKey(MapColor color);
    public bool TryUseItem(int index);
    public void CheckBuff();
    public bool TryAddItem(Item item);
    public void AddGold(int value);
    public void AddExp(int value);
    public int GetGold();
    public (int Health, int MaxHP) GetHealth();
    public (int BaseStr, int StrWithWeapon) GetStrength();
    public (int Lvl, int Exp) GetExperience();
    public void StopGame();
    public void RemoveKeysFromBackpack();

    /// <summary>
    /// Gets the current player state formatted as a DTO for saving.
    /// </summary>
    /// <returns>A PlayerData object containing the player's current state.</returns>
    PlayerData GetPlayerDataForSave();

    /// <summary>
    /// Restores the player state from saved data.
    /// </summary>
    /// <param name="playerData">The player data to restore from.</param>
    /// <returns>True if the player state was successfully restored, false otherwise.</returns>
    bool RestoreFromSave(PlayerData playerData);

}