using Rogue.Domain.Entities.Fighter.Enemy;

namespace Rogue.Domain.Entities.LevelComponents;

public class Level(int levelNumber = 0, int? seed = null)
{
    public int Seed { get; init; } = seed ?? Randomizer.SetNewSeed();
    public int LevelNumber { get; init; } = levelNumber;
    public List<List<Room?>> Matrix { get; init; } = [];
    public List<Room> Sequence { get; init; } = [];
    public List<Corridor> Corridors { get; init; } = [];
    public List<Enemy> Enemies { get; init; } = [];
    public Exit Exit { get; set; } = new(Point.Base);
    public int StartRoom { get; set; }
}
