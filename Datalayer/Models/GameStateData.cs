namespace Rogue.DataLayer.Models;

public class GameStateData
{
    public required PlayerData Player { get; set; }
    public required LevelData CurrentLevel { get; set; }
    //public required GameState CurrentGameState { get; set; }
    public required StatisticsData Statistics { get; set; }
    // Add other global game state properties if needed
}