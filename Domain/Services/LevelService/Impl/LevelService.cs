using Rogue.Common.Enums;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Domain.Handlers.LevelGenerator;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Services.PlayerService;
using Rogue.DataLayer.Models;
using Rogue.Domain.Options;

namespace Rogue.Domain.Services.LevelService.Impl;

public class LevelService(IPlayerService playerService) : ILevelService
{
    private int LevelNumber { get => _levels.Count; }

    private readonly IPlayerService _playerService = playerService;
    private readonly List<Level> _levels = [];

    public int GetLevelNumber() => CurrentLevel.LevelNumber;
    public Level GetCurrentLevel() => _levels.Last();
    private Level CurrentLevel { get => _levels.Last(); }

    public void GenerateLevel(float difficultyFactor = BalanceOptions.BaseDifficulty, int? seed = null)
    {
        Level level = new(LevelNumber + 1, seed);
        _levels.Add(level);
        BuildLevel(difficultyFactor);
    }

    private void BuildLevel(float difficultyFactor)
    {
        GeometryGenerator.GenerateLevel(CurrentLevel);
        EntityGenerator.GenerateItems(CurrentLevel, difficultyFactor);

        var startRoom = CurrentLevel.Sequence[CurrentLevel.StartRoom];
        var point = PointGenerator.GeneratePoint(CurrentLevel, startRoom);
        _playerService.SetHeroPos(point);
    }

    public bool IsLastLevel() => LevelNumber == GameOptions.WinCondition;

    public void StopGame()
    {
        _levels.Clear();
    }
    public void AddEnemy(Enemy enemy) => CurrentLevel.Enemies.Add(enemy);
    public void AddItem(Room room, Item item) => room.Items.Add(item);
    public void RemoveEnemy(Enemy enemy) => CurrentLevel.Enemies.Remove(enemy);

    public void RemoveItem(Item item)
    {
        _ = CurrentLevel.Sequence.FirstOrDefault(room => room.Items.Remove(item));
    }

    public Enemy? GetEnemy(Point pos) => CurrentLevel.Enemies.FirstOrDefault(enemy => enemy.Point == pos);

    public Item? GetItem(Point pos)
    {
        return CurrentLevel.Sequence
            .SelectMany(room => room.Items)
            .FirstOrDefault(item => item.Point == pos);
    }


    public Door? GetDoor(Point pos)
    {
        return CurrentLevel.Sequence
            .SelectMany(room => room.Doors.Values)
            .FirstOrDefault(door => door.Point == pos);
    }


    public Entity? GetEntity(Point pos)
    {
        return (CurrentLevel.Exit?.Point == pos)
            ? CurrentLevel.Exit
            : GetEnemy(pos) ?? GetDoor(pos) as Entity ?? GetItem(pos);
    }

    public Room? GetRoom(Point pos) =>
        CurrentLevel.Sequence.FirstOrDefault
        (
            room =>
            room.TopLeft.X < pos.X &&
            room.TopLeft.Y < pos.Y &&
            room.BotRight.X > pos.X &&
            room.BotRight.Y > pos.Y
        );

    public bool IsInsideRoom(Point pos) => GetRoom(pos) is not null;

    public bool IsInsideCorridor(Point pos)
    {
        foreach (var corridor in CurrentLevel.Corridors)
        {
            for (var i = 0; i < corridor.Points.Count - 1; i++)
            {
                var point1 = corridor.Points[i];
                var point2 = corridor.Points[i + 1];

                if (point1.X == point2.X && pos.X == point1.X)
                {
                    if (IsBetween(pos.Y, point1.Y, point2.Y)) { return true; }
                }
                else if (point1.Y == point2.Y && pos.Y == point1.Y)
                {
                    if (IsBetween(pos.X, point1.X, point2.X)) { return true; }
                }
            }
        }
        return false;

        static bool IsBetween(int value, int a, int b)
        {
            return (value >= Math.Min(a, b) && (value <= Math.Max(a, b)));
        }
    }

    public LevelData GetLevelDataForSave()
    {
        Level current = CurrentLevel;
        var levelData = new LevelData
        {
            LevelNumber = current.LevelNumber,
            Enemies = current.Enemies.Select(enemy => ConvertEnemyToEnemyData(enemy)).ToList(),
            ItemsOnMap = current.Sequence.SelectMany(room => room.Items).Select(item => ConvertItemToItemData(item)).ToList(),
            Doors = current.Sequence.SelectMany(room => room.Doors.Values).Select(door => ConvertDoorToDoorData(door)).ToList(),
            ExitPosition = current.Exit.Point,

            // Populate structural data
            Rooms = current.Sequence.Select(room => ConvertRoomToRoomData(room)).ToList(),
            Corridors = current.Corridors.Select(corridor => ConvertCorridorToCorridorData(corridor)).ToList(),
            Map = null // Set Map to null here, as SaveLoadService combines it
        };
        return levelData;
    }

    private static RoomData ConvertRoomToRoomData(Room room)
    {
        return new RoomData
        {
            Number = room.Number,
            TopLeft = room.TopLeft,
            BotRight = room.BotRight
        };
    }

    private static CorridorData ConvertCorridorToCorridorData(Corridor corridor)
    {
        return new CorridorData
        {
            Type = corridor.Type,
            Points = [.. corridor.Points] // Convert ImmutableList to List for serialization
        };
    }

    private static EnemyData ConvertEnemyToEnemyData(Enemy enemy)
    {
        bool isGhostInvisible = false;
        int ghostinvisibleTime = 0;

        if (enemy is Ghost ghost)
        {
            isGhostInvisible = ghost.IsInvisible;
            ghostinvisibleTime = ghost.InvisibleTime;
        }

        return new EnemyData
        {
            Type = enemy.EnemyType,
            Position = enemy.Point,
            CurrentHP = enemy.Health,
            MaxHealth = enemy.MaxHP,
            Strength = enemy.Strength,
            Dexterity = enemy.Dexterity,
            Speed = enemy.Speed,
            AggroRange = enemy.AggroRange,
            IsSleeping = enemy.IsSleeping,
            GuaranteedDodge = enemy.GuaranteedDodge,
            GuaranteedAttack = enemy.GuaranteedAttack,
            IsMimicRevealed = enemy is Mimic mimic && mimic.IsRevealed,
            IsGlostInvisible = isGhostInvisible,
            GhostInvisibleTime = ghostinvisibleTime
        };
    }

    private static ItemData ConvertItemToItemData(Item item)
    {
        var itemData = new ItemData
        {
            Name = item.Name,
            Type = item.ItemType,
            Position = item.Point,
            Value = null,
            Attribute = null
        };

        switch (item)
        {
            case Food food: itemData.Value = food.BonusHP; break;
            case Potion potion:
                itemData.Value = potion.Bonus;
                itemData.Attribute = $"{potion.Attribute}:{potion.Time}";
                break;
            case Scroll scroll:
                itemData.Value = scroll.Bonus;
                itemData.Attribute = scroll.Attribute.ToString();
                break;
            case Weapon weapon: itemData.Value = weapon.Strength; break;
            case Key key: itemData.Attribute = key.Color.ToString(); break;
            case Treasure treasure: itemData.Value = treasure.Value; break;
        }

        return itemData;
    }

    private static DoorData ConvertDoorToDoorData(Door door)
    {
        return new DoorData
        {
            Position = door.Point,
            IsOpened = door.IsOpened,
            Color = door.Color
        };
    }

    public bool RestoreFromSave(LevelData levelData)
    {
        try
        {
            if (levelData == null || levelData.Map == null || levelData.Rooms == null || levelData.Corridors == null)
            {
                throw new ArgumentException("RestoreFromSave failed: LevelData, MapData, Rooms, or Corridors data is null");
            }

            _levels.Clear();
            Level level = new(levelData.LevelNumber, null);
            _levels.Add(level);

            level.Sequence.Clear();
            level.Corridors.Clear();

            // Recreate Rooms
            var roomMap = new Dictionary<int, Room>(); // Map Number to Room for easy lookup
            foreach (var roomData in levelData.Rooms)
            {
                Room room = new(roomData.Number)
                {
                    TopLeft = roomData.TopLeft,
                    BotRight = roomData.BotRight
                };
                level.Sequence.Add(room);
                roomMap.Add(room.Number, room);
            }
            level.Sequence.Sort((a, b) => a.Number.CompareTo(b.Number)); // Ensure sequence is ordered

            // Recreate Corridors
            foreach (var corridorData in levelData.Corridors)
            {
                Corridor corridor = new Corridor(corridorData.Type);
                corridor.Points.Clear();
                corridor.Points.AddRange(corridorData.Points);
                level.Corridors.Add(corridor);
            }

            // Set Exit
            level.Exit ??= new Exit(levelData.ExitPosition);
            level.Exit.Point = levelData.ExitPosition;

            // Restore enemies
            level.Enemies.Clear();
            if (levelData.Enemies != null)
            {
                foreach (var enemyData in levelData.Enemies)
                {
                    Enemy? enemy = CreateEnemyFromData(enemyData);
                    if (enemy is not null) level.Enemies.Add(enemy);
                }
            }

            // Restore items
            foreach (var room in level.Sequence) room.Items.Clear();
            if (levelData.ItemsOnMap != null)
            {
                foreach (var itemData in levelData.ItemsOnMap)
                {
                    if (itemData.Position != null)
                    {
                        Item? item = CreateItemFromData(itemData);
                        if (item != null)
                        {
                            Room? targetRoom = GetRoom(itemData.Position);
                            if (targetRoom != null)
                            {
                                item.Point = itemData.Position;
                                targetRoom.Items.Add(item);
                            }
                            else
                            {
                                throw new ArgumentException($"Could not find room for item {itemData.Name} at {itemData.Position}.");
                            }
                        }
                    }
                }
            }

            // Create Door objects based on the re-established connections/entries
            RecreateDoors(levelData.Doors, level);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error restoring level: {ex.Message}");
        }
        return true;
    }


    /// <summary>
    /// Recreactes door by doorData.
    /// </summary>
    /// <param name="doorDataList">List of doors data from save file.</param>
    /// <param name="level">Current level to recreate.</param>
    private static void RecreateDoors(List<DoorData>? doorDataList, Level level)
    {
        if (doorDataList is null) return;

        foreach (var doorData in doorDataList.Where(doorData => doorData is not null))
        {
            var point = doorData.Position;
            var color = doorData.Color;
            var IsOpened = doorData.IsOpened;

            Room? room = null;
            foreach (var item in level.Sequence)
            {
                if (item.TopLeft.X <= point.X
                    && item.TopLeft.Y <= point.Y
                    && item.BotRight.X >= point.X
                    && item.BotRight.Y >= point.Y)
                {
                    room = item;
                    break;
                }
            }

            if (room is null) { continue; }

            var pair = room.Entries.FirstOrDefault(pair => pair.Value == point);

            Door door = new(point, color)
            {
                IsOpened = IsOpened,
            };
            room.Doors[pair.Key] = door;
        }
    }

    private static Enemy? CreateEnemyFromData(EnemyData enemyData)
    {
        Enemy? enemy = enemyData.Type switch
        {
            EnemyType.Ogre => new Ogre(enemyData.Position),
            EnemyType.Zombie => new Zombie(enemyData.Position),
            EnemyType.Vampire => new Vampire(enemyData.Position),
            EnemyType.SnakeMage => new SnakeMage(enemyData.Position),
            EnemyType.Mimic => new Mimic(enemyData.Position),
            EnemyType.Ghost => new Ghost(enemyData.Position),
            // Add cases for other specific enemy types...
            _ => throw new NotSupportedException("Not supported enemy to restore.")
        };

        if (enemy is null) throw new ArgumentException("EnemyData is corrupted. Can't create enemy.");

        enemy.Health = enemyData.CurrentHP;
        enemy.MaxHP = enemyData.MaxHealth;
        enemy.Strength = enemyData.Strength;
        enemy.Dexterity = enemyData.Dexterity;
        enemy.Speed = enemyData.Speed;
        enemy.AggroRange = enemyData.AggroRange;
        enemy.IsSleeping = enemyData.IsSleeping;
        enemy.GuaranteedDodge = enemyData.GuaranteedDodge;
        enemy.GuaranteedAttack = enemyData.GuaranteedAttack;

        if (enemy is Mimic mimic)
        {
            mimic.IsRevealed = enemyData.IsMimicRevealed;
        }
        else if (enemy is Ghost ghost)
        {
            ghost.IsInvisible = enemyData.IsGlostInvisible;
            ghost.InvisibleTime = enemyData.GhostInvisibleTime;
        }
        return enemy;
    }

    private static Item? CreateItemFromData(ItemData itemData)
    {
        Item? item = null;
        Point position = itemData.Position ?? Point.Base; // Use saved position

        switch (itemData.Type)
        {
            case ItemType.Food:
                item = new Food(position);
                break;

            case ItemType.Potion:
                if (itemData.Value.HasValue && itemData.Attribute != null)
                {
                    var parts = itemData.Attribute.Split(':');
                    if (parts.Length >= 2 &&
                        Enum.TryParse<AttributeType>(parts[0], out var attribute) &&
                        int.TryParse(parts[1], out var time))
                    {
                        item = new Potion(position, attribute, itemData.Value.Value, time);
                    }
                }
                break;

            case ItemType.Scroll:
                if (itemData.Value.HasValue && itemData.Attribute != null)
                {
                    if (Enum.TryParse<AttributeType>(itemData.Attribute, out var attribute))
                    {
                        item = new Scroll(position, attribute, itemData.Value.Value);
                    }
                }
                break;

            case ItemType.Weapon:
                if (itemData.Value.HasValue)
                {
                    item = new Weapon(position, null, itemData.Name, itemData.Value.Value);
                }
                break;

            case ItemType.Key:
                if (itemData.Attribute != null)
                {
                    if (Enum.TryParse<MapColor>(itemData.Attribute, out var color))
                    {
                        item = new Key(position, color);
                    }
                }
                break;

            case ItemType.Treasure:
                if (itemData.Value.HasValue)
                {
                    item = new Treasure(position, itemData.Value.Value);
                }
                break;
                // No case for ItemType.Unknown needed as we return null below    
        }

        if (item == null)
        {
            throw new ArgumentException($"Warning: Could not create item of type {itemData.Type} named '{itemData.Name}' during load.");
        }

        return item; // Return null if item couldn't be created
    }
}