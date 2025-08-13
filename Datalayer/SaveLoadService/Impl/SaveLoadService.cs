using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.StatisticService;
using System.Text.Json;
using Rogue.DataLayer.Models;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Services.MessageService;

namespace Rogue.DataLayer.SaveLoadService.Impl;

public class SaveLoadService(
    IPlayerService playerService,
    ILevelService levelService,
    IMapService mapService,
    IStatisticService statisticService,
    IUpdateService updateService) : ISaveLoadService
{
    private readonly IPlayerService _playerService = playerService;
    private readonly ILevelService _levelService = levelService;
    private readonly IMapService _mapService = mapService;
    private readonly IStatisticService _statisticService = statisticService;
    private readonly IUpdateService _updateService = updateService;

    private readonly JsonSerializerOptions _JSONSerializerOptions = new() { WriteIndented = true, };
    private readonly JsonSerializerOptions _JSONDeserializeroptions = new() { };


    public void SaveGame(string filePath)
    {
        // 1. Gather data from services
        PlayerData playerData = _playerService.GetPlayerDataForSave();
        LevelData levelData = _levelService.GetLevelDataForSave();
        MapData mapData = _mapService.GetMapDataForSave();
        StatisticsData statisticsData = _statisticService.GetStatisticsDataForSave();

        // Combine map data into level data
        levelData.Map = mapData;

        // Assemble the final GameStateData DTO
        var gameStateData = new GameStateData
        {
            Player = playerData,
            CurrentLevel = levelData,
            Statistics = statisticsData
        };

        // 2. Serialize to JSON
        string jsonString = JsonSerializer.Serialize(gameStateData, _JSONSerializerOptions);

        // 3. Write to file
        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, jsonString);
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
        }
    }


    /// <summary>
    /// Loads a saved game from the specified file path, 
    /// deserializes the JSON data, and returns the game state.
    /// </summary>
    /// <param name="filePath">The full path to the save file.</param>
    /// <returns>The deserialized GameStateData containing all game state information.</returns>
    private GameStateData LoadGameFromJSON(string filePath)
    {
        try
        {
            // Check if file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Save file not found: {filePath}");
            }

            // Read the JSON content
            string jsonString = File.ReadAllText(filePath);

            // Deserialize the JSON string into GameStateData
            GameStateData? gameStateData = JsonSerializer.Deserialize<GameStateData>(jsonString, _JSONDeserializeroptions);
            if (gameStateData is null)
            {
                throw new InvalidOperationException("Failed to deserialize save file data");
            }

            // Return the deserialized GameStateData
            return gameStateData;
        }
        catch (JsonException ex)
        {
            // Handle JSON parsing errors
            throw new FormatException($"Save file is corrupted or in an invalid format: {ex.Message}", ex);
        }
        catch (Exception)
        {
            throw; // Re-throw to allow caller to handle or display the error
        }
    }


    /// <summary>
    /// Applies the loaded game state data to restore the game to a previous state.
    /// This distributes the data to the appropriate services to reconstruct the game state.
    /// </summary>
    /// <param name="gameStateData">The deserialized GameStateData containing all game state information.</param>
    /// <returns>True if the game state was successfully restored, false otherwise.</returns>
    private bool RestoreGameState(GameStateData gameStateData)
    {

        // Validate the input data
        if (gameStateData == null)
        {
            throw new ArgumentNullException(nameof(gameStateData), "Game state data cannot be null");
        }

        // Apply the data to each service in the correct order
        // First restore map and level since they define the game world structure
        bool levelRestored = _levelService.RestoreFromSave(gameStateData.CurrentLevel);
        if (!levelRestored)
        {
            throw new ArgumentException("Failed to restore level data");
        }

        // Restore the player after the world is set up
        bool playerRestored = _playerService.RestoreFromSave(gameStateData.Player);
        if (!playerRestored)
        {
            throw new ArgumentException("Failed to restore player data");
        }
        bool mapRestored = _mapService.RestoreFromSave(gameStateData.CurrentLevel.Map!);
        if (!mapRestored)
        {
            throw new ArgumentException("Failed to restore map data");
        }

        // Restore statistics
        bool statisticsRestored = _statisticService.RestoreFromSave(gameStateData.Statistics);
        if (!statisticsRestored)
        {
            throw new ArgumentException("Failed to restore statistics data");
        }

        return true;
    }


    public bool LoadGame(string filePath)
    {
        try
        {
            // Load the game data
            GameStateData gameStateData = LoadGameFromJSON(filePath);

            // Restore the game state
            return RestoreGameState(gameStateData);
        }
        catch (Exception ex)
        {
            // Handle any exceptions that occurred during loading or restoring
            _updateService.Error(ex);
            return false;
        }
    }


    public bool IsSaveExist(string filePath) => File.Exists(filePath);


    public void DeleteSave(string filePath)
    {
        if (!File.Exists(filePath)) return;

        try { File.Delete(filePath); }
        catch (Exception ex)
        {
            _updateService.Error(ex);
        }
    }
}