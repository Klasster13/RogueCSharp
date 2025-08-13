using Rogue.DataLayer.Models;

namespace Rogue.DataLayer.SaveLoadHistoryService;

public interface ISaveLoadHistoryService
{
    /// <summary>
    /// Player placement after finishing game
    /// </summary>
    public int PlayerPlacement { get; }

    /// <summary>
    /// Adds current statistics to history and saves it to a JSON file.
    /// </summary>
    /// <param name="currentStatistics">The current statistics to add to history.</param>
    /// <param name="filePath">The path to the JSON file.</param>
    void SaveStatisticsToHistory(StatisticsData currentStatistics, string filePath);

    /// <summary>
    /// Checks if a statistics history file exists at the specified path.
    /// </summary>
    /// <param name="filePath">The path to check.</param>
    /// <returns>True if the file exists, false otherwise.</returns>
    bool DoesStatisticsHistoryFileExist(string filePath);

    /// <summary>
    /// Convert history data from file to string array.
    /// </summary>
    /// <returns>Array of strings with previous statistics.</returns>
    public (string Statistic, bool WinnerState)[] GetHistoryForPrint();
}