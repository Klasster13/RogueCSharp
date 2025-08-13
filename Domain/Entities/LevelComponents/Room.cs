using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.LevelComponents;

public class Room
{
    public int Number { get; set; }
    public Point TopLeft { get; set; }
    public Point BotRight { get; set; }
    public Dictionary<Direction, Room> Connections { get; private set; } = [];
    public Dictionary<Direction, Point> Entries { get; private set; } = [];
    public Dictionary<Direction, Door> Doors { get; private set; } = [];
    public Point Grid { get; set; } = Point.Base;
    public List<Item.Item> Items { get; private set; } = [];


    public Room(int number)
    {
        Number = number;
        int x1 = Randomizer.Next(LevelOptions.SectorWidth / 2 - 2) + number % LevelOptions.RoomsPerSide * LevelOptions.SectorWidth;
        int y1 = Randomizer.Next(LevelOptions.SectorHeight / 2 - 2) + number / LevelOptions.RoomsPerSide * LevelOptions.SectorHeight;
        int x2 = Randomizer.Next(LevelOptions.SectorWidth / 2 - 1) + LevelOptions.SectorWidth / 2 + number % LevelOptions.RoomsPerSide * LevelOptions.SectorWidth;
        int y2 = Randomizer.Next(LevelOptions.SectorHeight / 2 - 1) + LevelOptions.SectorHeight / 2 + number / LevelOptions.RoomsPerSide * LevelOptions.SectorHeight;

        TopLeft = new(y1, x1);
        BotRight = new(y2, x2);
    }
}
