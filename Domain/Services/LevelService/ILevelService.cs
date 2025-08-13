using Rogue.DataLayer.Models;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Domain.Options;

namespace Rogue.Domain.Services.LevelService;

public interface ILevelService
{
    public bool IsLastLevel();
    public void StopGame();
    public int GetLevelNumber();
    public Level GetCurrentLevel();
    public void GenerateLevel(float difficultyFactor = BalanceOptions.BaseDifficulty, int? seed = null);

    public void AddEnemy(Enemy enemy);
    public void RemoveEnemy(Enemy enemy);

    public void AddItem(Room room, Item item);
    public void RemoveItem(Item item);

    public Enemy? GetEnemy(Point pos);
    public Item? GetItem(Point pos);
    public Door? GetDoor(Point pos);

    public Entity? GetEntity(Point pos);
    public Room? GetRoom(Point pos);

    public bool IsInsideRoom(Point pos);
    public bool IsInsideCorridor(Point pos);

    /// <summary>
    /// Gets the current level state (excluding map visual data) formatted as a DTO for saving.
    /// </summary>
    /// <returns>A LevelData object containing the current level's structure and entities.</returns>
    LevelData GetLevelDataForSave();

    /// <summary>
    /// Restores the level state from saved data.
    /// </summary>
    /// <param name="levelData">The level data to restore from.</param>
    /// <returns>True if the level state was successfully restored, false otherwise.</returns>
    bool RestoreFromSave(LevelData levelData);
}
