using Rogue.Common;
using Rogue.DataLayer.Models;

namespace Rogue.Domain.Services.StatisticService.Impl;

public class StatisticService : IStatisticService
{
    private Statistic _fullStatistic = new();
    private Statistic _currentLevelStatistic = new();

    public string PlayerName { get => _fullStatistic.PlayerName; set => _fullStatistic.PlayerName = value; }


    public void IncreaseGold(int value)
    {
        _fullStatistic.Gold += value;
        _currentLevelStatistic.Gold += value;
    }

    public void IncreasePlayerLevel()
    {
        _fullStatistic.PlayerLevel++;
        _currentLevelStatistic.PlayerLevel++;
    }

    public void IncreaseLevelsCleared()
    {
        _fullStatistic.LevelCleared++;
        _currentLevelStatistic.LevelCleared++;
    }

    public void IncreaseEnemiesKilled()
    {
        _fullStatistic.EnemiesKilled++;
        _currentLevelStatistic.EnemiesKilled++;
    }

    public void IncreaseFoodEaten()
    {
        _fullStatistic.FoodEaten++;
        _currentLevelStatistic.FoodEaten++;
    }

    public void IncreasePotionsDrunk()
    {
        _fullStatistic.PotionsDrunk++;
        _currentLevelStatistic.PotionsDrunk++;
    }

    public void IncreaseScrollsUsed()
    {
        _fullStatistic.ScrollsUsed++;
        _currentLevelStatistic.ScrollsUsed++;
    }

    public void IncreaseHitsDealt()
    {
        _fullStatistic.HitsDealt++;
        _currentLevelStatistic.HitsDealt++;
    }

    public void IncreaseHitsTaken()
    {
        _fullStatistic.HitsTaken++;
        _currentLevelStatistic.HitsTaken++;
    }

    public void IncreaseMoves()
    {
        _fullStatistic.Moves++;
        _currentLevelStatistic.Moves++;
    }

    public void StopGame() => _fullStatistic = new();
    public void SetWinner() => _fullStatistic.Winner = true;
    public void StartNewLevelStatistic() => _currentLevelStatistic = new();
    public Statistic GetCurrentStatistic() => _currentLevelStatistic;

    public string[] GetStatisticForPrint()
    {
        const int labelWidth = 20;
        const int valueWidth = 10;

        return
        [
            "Player Name:".PadRight(labelWidth) + _fullStatistic.PlayerName.PadLeft(valueWidth),
            "Gold:".PadRight(labelWidth) + _fullStatistic.Gold.ToString().PadLeft(valueWidth),
            "Player level:".PadRight(labelWidth) + _fullStatistic.PlayerLevel.ToString().PadLeft(valueWidth),
            "Levels Cleared:".PadRight(labelWidth) + _fullStatistic.LevelCleared.ToString().PadLeft(valueWidth),
            "Enemies Killed:".PadRight(labelWidth) + _fullStatistic.EnemiesKilled.ToString().PadLeft(valueWidth),
            "Food Eaten:".PadRight(labelWidth) + _fullStatistic.FoodEaten.ToString().PadLeft(valueWidth),
            "Potions Drunk:".PadRight(labelWidth) + _fullStatistic.PotionsDrunk.ToString().PadLeft(valueWidth),
            "Scrolls Used:".PadRight(labelWidth) + _fullStatistic.ScrollsUsed.ToString().PadLeft(valueWidth),
            "Hits dealt:".PadRight(labelWidth) + _fullStatistic.HitsDealt.ToString().PadLeft(valueWidth),
            "Hits taken:".PadRight(labelWidth) + _fullStatistic.HitsTaken.ToString().PadLeft(valueWidth),
            "Moves:".PadRight(labelWidth) + _fullStatistic.Moves.ToString().PadLeft(valueWidth)
        ];
    }

    public StatisticsData GetStatisticsDataForSave()
    {
        return new StatisticsData
        {
            Winner = _fullStatistic.Winner,
            PlayerName = _fullStatistic.PlayerName,
            PlayerLevel = _fullStatistic.PlayerLevel,
            Gold = _fullStatistic.Gold,
            LevelCleared = _fullStatistic.LevelCleared,
            EnemiesKilled = _fullStatistic.EnemiesKilled,
            FoodEaten = _fullStatistic.FoodEaten,
            PotionsDrunk = _fullStatistic.PotionsDrunk,
            ScrollsUsed = _fullStatistic.ScrollsUsed,
            HitsDealt = _fullStatistic.HitsDealt,
            HitsTaken = _fullStatistic.HitsTaken,
            Moves = _fullStatistic.Moves
        };
    }

    public bool RestoreFromSave(StatisticsData statisticsData)
    {
        ArgumentNullException.ThrowIfNull(statisticsData, nameof(statisticsData));
        try
        {
            // Restore the fields available in StatisticsData
            _fullStatistic.Winner = statisticsData.Winner;
            _fullStatistic.PlayerLevel = statisticsData.PlayerLevel;
            _fullStatistic.PlayerName = statisticsData.PlayerName;
            _fullStatistic.Gold = statisticsData.Gold;
            _fullStatistic.LevelCleared = statisticsData.LevelCleared;
            _fullStatistic.EnemiesKilled = statisticsData.EnemiesKilled;
            _fullStatistic.FoodEaten = statisticsData.FoodEaten;
            _fullStatistic.PotionsDrunk = statisticsData.PotionsDrunk;
            _fullStatistic.ScrollsUsed = statisticsData.ScrollsUsed;
            _fullStatistic.HitsDealt = statisticsData.HitsDealt;
            _fullStatistic.HitsTaken = statisticsData.HitsTaken;
            _fullStatistic.Moves = statisticsData.Moves;

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error restoring statistics: {ex.Message}");
        }
    }
}
