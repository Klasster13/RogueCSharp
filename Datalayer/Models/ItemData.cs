
using Rogue.Domain.Entities;
using Rogue.Domain.Options.Enums;

namespace Rogue.DataLayer.Models;

public class ItemData
{
    public required string Name { get; set; }
    public required ItemType Type { get; set; }
    public int? Value { get; set; } // e.g., healing amount, damage bonus
    public Point? Position { get; set; } // Null if in inventory
    public string? Attribute { get; set; } // e.g. color for keys, effect type
    // Add other relevant item properties
}