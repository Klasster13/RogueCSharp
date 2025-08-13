using Rogue.Common;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Map;
using System.Collections.Generic;

namespace Rogue.DataLayer.Models;

public class PlayerData
{
    public required Point Position { get; set; }
    public int CurrentHP { get; set; }
    public int MaxHP { get; set; }
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int EquipedWeaponIndex { get; set; } = -1;
    public int Gold { get; set; }
    public int Experience { get; set; }
    public int Level { get; set; }
    public List<ItemData>? Inventory { get; set; }
    public string? StatusEffect { get; set; }

}