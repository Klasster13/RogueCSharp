using Rogue.Domain.Entities;
using System.Collections.Generic;

namespace Rogue.DataLayer.Models;

/// <summary>
/// Data Transfer Object for saving/loading room information.
/// </summary>
public class RoomData
{
    public int Number { get; set; } // Needed for Room constructor if we don't modify it drastically
    // Store essential geometry 
    public required Point TopLeft { get; set; }
    public required Point BotRight { get; set; }

    // We might not need to save Doors explicitly here if they are saved globally in LevelData,
    // but saving their positions relative to the room could be an alternative.
    // For now, relying on global DoorData list in LevelData.

    // Items are also saved globally in LevelData.ItemsOnMap referenced by position.
}