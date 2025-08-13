using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.LevelComponents;

public class Corridor(CorridorType type)
{
    public List<Point> Points { get; private set; } = [];
    public CorridorType Type { get; private set; } = type;
}
