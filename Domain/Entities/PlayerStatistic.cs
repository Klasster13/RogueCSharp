namespace Rogue.Domain.Entities;

public class PlayerStatistics
{
    public int PlayerLevel { get; set; }
    public int LevelsCleared { get; set; }
    public int Gold { get; set; }
    public int EnemiesKilled { get; set; }
    public int HitsDealt { get; set; }
    public int HitsTaken { get; set; }
    public int MissingHealth { get; set; }
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int MaxHealth { get; set; }
    public int FoodInInventory { get; set; }
    public int FoodEaten { get; set; }
    public int ScrollsUsed { get; set; }
}
