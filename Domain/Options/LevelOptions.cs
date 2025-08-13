namespace Rogue.Domain.Options;

public static class LevelOptions
{
    public const int Width = 90;
    public const int Height = 30;

    public const int RoomsPerSide = 3;

    public const int MaxRoomsNumber = RoomsPerSide * RoomsPerSide;

    public const int SectorHeight = Height / RoomsPerSide;
    public const int SectorWidth = Width / RoomsPerSide;

    public const int RoomSpawnChance = 50;
    public const int ItemSpawnChance = 50;
    public const int EnemySpawnChance = 50;

    public const int MinRangeBetweenItems = 2;

    public const int MaxEnemiesPerRoom = 2;
    public const int MaxEnemiesTotal = MaxEnemiesPerRoom * MaxRoomsNumber;

    public const int MaxItemsPerRoom = 3;
    public const int MaxItemsTotal = MaxItemsPerRoom * MaxRoomsNumber;

    public const int MaxEntitiesPerRoom = MaxEnemiesPerRoom + MaxItemsPerRoom + 2;
    public const int MaxEntitieTotal = MaxEnemiesTotal + MaxItemsTotal + 2;

    public const int DoorSpawnChance = 30;
}
