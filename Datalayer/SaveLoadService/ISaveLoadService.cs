using Rogue.DataLayer.Models;

namespace Rogue.DataLayer.SaveLoadService;

public interface ISaveLoadService
{
    /// <summary>
    /// Gathers the current game state from relevant services, 
    /// serializes it to JSON, and saves it to the specified file path.
    /// </summary>
    /// <param name="filePath">The full path to the save file.</param>
    void SaveGame(string filePath);

    /// <summary>
    /// Convenience method that loads a saved game and restores the game state in one operation.
    /// </summary>
    /// <param name="filePath">The full path to the save file.</param>
    /// <returns>True if the game was successfully loaded and restored, false otherwise.</returns>
    bool LoadGame(string filePath);

    /// <summary>
    /// Checks if there is save file in path.
    /// </summary>
    /// <param name="filePath">The full path to the save file.</param>
    /// <returns>True if save exist, false if not.</returns>
    bool IsSaveExist(string filePath);

    /// <summary>
    /// Delete save file after finishing game (lost/win).
    /// </summary>
    /// <param name="filePath">Path to save file.</param>
    public void DeleteSave(string filePath);
}