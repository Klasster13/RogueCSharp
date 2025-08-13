using Rogue.Common.Enums;
using Rogue.DataLayer.Models;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Map;

namespace Rogue.Domain.Services.MapService;

public interface IMapService
{
    public void InitMap();
    public void StopGame();
    public void ClearMap();
    public List<List<MapObject>> GetMap();
    public void SetMapSymbol(Point pos, MapSymbol symbol);
    public void MoveMapSymbol(Point oldPos, Point newPos);
    public void RemoveMapSymbol(Point point);
    public MapSymbol GetMapSymbol(Point pos);
    public void UpdatePlayerFov();

    /// <summary>
    /// Gets the current map (size and exploration status) formatted as a DTO for saving.
    /// </summary>
    /// <returns>A MapData object representing the persistent map state.</returns>
    public MapData GetMapDataForSave();

    /// <summary>
    /// Restores the map state from saved data.
    /// </summary>
    /// <param name="mapData">The map data to restore from.</param>
    /// <returns>True if the map state was successfully restored, false otherwise.</returns>
    bool RestoreFromSave(MapData mapData);
}
