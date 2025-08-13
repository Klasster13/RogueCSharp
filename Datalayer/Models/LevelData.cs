using Rogue.Domain.Entities;

namespace Rogue.DataLayer.Models;

public class LevelData
{
    public int LevelNumber { get; set; }
    public MapData? Map { get; set; }
    public List<EnemyData>? Enemies { get; set; }
    public List<ItemData>? ItemsOnMap { get; set; }
    public List<DoorData>? Doors { get; set; }
    public required Point ExitPosition { get; set; }

    // Added properties for level structure
    public required List<RoomData> Rooms { get; set; }
    public required List<CorridorData> Corridors { get; set; }
}