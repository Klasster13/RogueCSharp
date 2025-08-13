namespace Rogue.Common;

public class Statistic
{
    public bool Winner { get; set; } = false;
    public string PlayerName { get; set; } = string.Empty;
    public int Gold { get; set; } = 0;
    public int PlayerLevel { get; set; } = 0;
    public int LevelCleared { get; set; } = 0;
    public int EnemiesKilled { get; set; } = 0;
    public int FoodEaten { get; set; } = 0;
    public int PotionsDrunk { get; set; } = 0;
    public int ScrollsUsed { get; set; } = 0;
    public int HitsDealt { get; set; } = 0;
    public int HitsTaken { get; set; } = 0;
    public int Moves { get; set; } = 0;
}
