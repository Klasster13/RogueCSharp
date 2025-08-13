using Rogue.Common;
using Rogue.DataLayer.Models;

namespace Rogue.Domain.Services.StatisticService;

public interface IStatisticService
{
    public void StopGame();
    public void SetWinner();
    public string[] GetStatisticForPrint();
    public string PlayerName { get; set; }
    public void IncreaseGold(int value);
    public void IncreasePlayerLevel();
    public void IncreaseLevelsCleared();
    public void IncreaseEnemiesKilled();
    public void IncreaseFoodEaten();
    public void IncreasePotionsDrunk();
    public void IncreaseScrollsUsed();
    public void IncreaseHitsDealt();
    public void IncreaseHitsTaken();
    public void IncreaseMoves();

    /// <summary>
    /// Gets the current game statistics formatted as a DTO for saving.
    /// </summary>
    /// <returns>A StatisticsData object containing the current statistics.</returns>
    StatisticsData GetStatisticsDataForSave();

    /// <summary>
    /// Restores the statistics from saved data.
    /// </summary>
    /// <param name="statisticsData">The statistics data to restore from.</param>
    /// <returns>True if the statistics were successfully restored, false otherwise.</returns>
    bool RestoreFromSave(StatisticsData statisticsData);


    public void StartNewLevelStatistic();
    public Statistic GetCurrentStatistic();
}
