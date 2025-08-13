namespace Rogue.DataLayer.Models;

public class StatisticsData
{
    // Reflect properties from StatisticService or Statistic class
    public bool Winner { get; set; } = false;
    public string PlayerName { get; set; } = string.Empty;
    public int Gold { get; set; }
    public int PlayerLevel { get; set; }
    public int LevelCleared { get; set; }
    public int EnemiesKilled { get; set; }
    public int FoodEaten { get; set; }
    public int PotionsDrunk { get; set; }
    public int ScrollsUsed { get; set; }
    public int HitsDealt { get; set; }
    public int HitsTaken { get; set; }
    public int Moves { get; set; }
}