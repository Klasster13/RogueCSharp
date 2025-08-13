using Rogue.DataLayer.Models;
using Rogue.DataLayer.Options;
using Rogue.Domain.Services.UpdateService;
using System.Reflection;
using System.Text.Json;

namespace Rogue.DataLayer.SaveLoadHistoryService.Impl;

public class SaveLoadHistoryService(IUpdateService updateService) : ISaveLoadHistoryService
{
    private readonly IUpdateService _updateService = updateService;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    public int PlayerPlacement { get; set; } = 0;


    public bool DoesStatisticsHistoryFileExist(string filePath) => File.Exists(filePath);


    public void SaveStatisticsToHistory(StatisticsData currentStatistics, string filePath)
    {
        try
        {
            var historyData = new StatisticsHistoryData();
            // Load existing history if available
            if (File.Exists(filePath))
            {
                historyData = LoadStatisticsHistory(filePath);
            }

            // Add current statistics to history
            historyData.Statistics.Add(currentStatistics);

            // Sort heistory
            SortHistoryData(historyData);

            // Look for player placement in all history
            PlayerPlacement = historyData.Statistics.IndexOf(currentStatistics);

            // Save updated history
            SaveHistoryToJSON(historyData, filePath);
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
        }
    }


    /// <summary>
    /// Sort history data by gold.
    /// If equal sort by winner condition,
    /// then if equal sort by cleared levels.
    /// </summary>
    /// <param name="historyData">History data to sort.</param>
    private static void SortHistoryData(StatisticsHistoryData historyData)
    {
        if (historyData?.Statistics is null || historyData.Statistics.Count == 0) return;

        historyData.Statistics.Sort(CompareStatistic);

        // Local sorting function
        static int CompareStatistic(StatisticsData a, StatisticsData b)
        {
            // Compare by gold
            int goldComparsion = b.Gold.CompareTo(a.Gold);
            if (goldComparsion != 0) return goldComparsion;

            // If gold count is equal compare by winner state
            var winComparsion = b.Winner.CompareTo(a.Winner);
            if (winComparsion != 0) return winComparsion;

            // Finally compare by cleared levels count
            return b.LevelCleared.CompareTo(a.LevelCleared);
        }
    }


    /// <summary>
    /// Loads statistics history data from a JSON file.
    /// </summary>
    /// <param name="filePath">The path to the JSON file.</param>
    /// <returns>The loaded StatisticsHistoryData object.</returns>
    private StatisticsHistoryData LoadStatisticsHistory(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new StatisticsHistoryData();
            }

            string jsonString = File.ReadAllText(filePath);

            StatisticsHistoryData? historyData = JsonSerializer.Deserialize<StatisticsHistoryData>(jsonString, _options);

            if (historyData == null)
            {
                throw new ArgumentNullException(nameof(historyData), "Failed to deserialize statistics history data");
            }

            return historyData;
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
            return new StatisticsHistoryData();
        }
    }


    /// <summary>
    /// Saves statistics history data to a JSON file.
    /// </summary>
    /// <param name="statisticsHistoryData">The statistics history data to save.</param>
    /// <param name="filePath">The path to the JSON file.</param>
    private void SaveHistoryToJSON(StatisticsHistoryData statisticsHistoryData, string filePath)
    {
        try
        {
            string jsonString = JsonSerializer.Serialize(statisticsHistoryData, _options);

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


    public (string, bool)[] GetHistoryForPrint()
    {
        var filePath = SaveOptions.StatsHistoryFilePath;

        if (!File.Exists(filePath))
        {
            return [];
        }
        try
        {
            var historyData = LoadStatisticsHistory(filePath);

            if (historyData?.Statistics is null)
            {
                throw new ArgumentNullException(nameof(historyData), "Failed to deserialize statistics history data");
            }

            return historyData.Statistics.Select(data => (StatisticToString(data), data.Winner)).ToArray();
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
            return [];
        }
    }


    /// <summary>
    /// Convert statistic data to string.
    /// </summary>
    /// <param name="data">Data need to convert.</param>
    /// <returns>String with data.</returns>
    private static string StatisticToString(StatisticsData data)
    {
        return $"{data.PlayerName,-11}:{data.PlayerLevel,2} Gold:{data.Gold,4} Lvl:{data.LevelCleared,2}"
                + $" K:{data.EnemiesKilled,3} F/P/S:{data.FoodEaten,2}/{data.PotionsDrunk,2}/{data.ScrollsUsed,2}"
                + $" Hits D/T:{data.HitsDealt,3}/{data.HitsTaken,3} Moves:{data.Moves,5}";
    }
}