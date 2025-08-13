using Rogue.Common.Enums;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;
using Rogue.Domain.Handlers.EntityBuilders.FighterBuilder.SpecificBuilder;
using Rogue.Domain.Handlers.EntityBuilders.ItemBuilder;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;
using System.Collections.ObjectModel;

namespace Rogue.Domain.Handlers.LevelGenerator;

/// <summary>
/// Static class to generate entities in current level.
/// </summary>
public static class EntityGenerator
{
    private static Level? _level;
    const int maxAttemptsForRoom = 10;
    const int maxAttemptsForPoint = 30;

    private static readonly Dictionary<ItemType, int> _baseItemCost = new()
        {
            { ItemType.Treasure,    100 },
            { ItemType.Food,        80 },
            { ItemType.Potion,      60 },
            { ItemType.Scroll,      40 },
            { ItemType.Weapon,      20 }
        };

    private static readonly Dictionary<EnemyType, int> _baseEnemyCosts = new()
        {
            { EnemyType.Zombie,     100 },
            { EnemyType.Ghost,      80 },
            { EnemyType.SnakeMage,  60 },
            { EnemyType.Ogre,       40 },
            { EnemyType.Vampire,    20 }
        };

    /// <summary>
    /// Spawn all entities in current level.
    /// </summary>
    /// <param name="level">Current level to work with.</param>
    /// <param name="difficultyFactor">Difficulty factor for generation..</param>    
    public static void GenerateItems(Level? level, float difficultyFactor)
    {
        ArgumentNullException.ThrowIfNull(level);

        _level = level;

        SpawnExit();
        SpawnItems(difficultyFactor);
        SpawnEnemies(difficultyFactor);
        SpawnDoors();
    }


    /// <summary>
    /// Checks if position blocks entry in room.
    /// </summary>
    /// <param name="room">Room for checking.</param>
    /// <param name="pos">Position in room for checking.</param>
    /// <returns>True if position is not blocking any entry in room, false otherwise.</returns>
    private static bool IsBlockingEntry(Room room, Point pos)
    {
        for (int shift = -1; shift <= 1; shift += 2)
        {
            if (room.Entries.Values.Any(entry =>
                    entry == pos with { X = pos.X + shift } ||
                    entry == pos with { Y = pos.Y + shift }))
                return true;
        }
        return false;
    }


    /// <summary>
    /// Spawn exit in random room but not in startRoom.
    /// </summary>
    private static void SpawnExit()
    {
        for (int attemptsForRoom = 0; attemptsForRoom < maxAttemptsForRoom; attemptsForRoom++)
        {
            int index = Randomizer.Next(_level!.Sequence.Count);
            if (index == _level.StartRoom) { continue; }

            for (int attemptsForPoint = 0; attemptsForPoint < maxAttemptsForPoint; attemptsForPoint++)
            {
                Point pos = PointGenerator.GeneratePoint(_level, _level.Sequence[index]);
                if (Point.CheckPoint(pos) && !IsBlockingEntry(_level!.Sequence[index], pos))
                {
                    Exit exit = new(pos);
                    _level.Exit = exit;
                    return;
                }
            }
        }
        throw new ArgumentException("Can't get room for exit.");
    }


    /// <summary>
    /// Spawn items in every room of current level.
    /// Does not spawn keys.
    /// </summary>
    /// <param name="difficultyFactor">
    /// Difficulty factor. Effects on item's count, item's bonuses.
    /// </param>
    private static void SpawnItems(float difficultyFactor)
    {
        const int costReductionStep = 21;
        var itemTypeCost = _baseItemCost;

        foreach (var room in _level!.Sequence.OrderBy(_ => Randomizer.Next()))
        {
            int itemsToSpawn = CalculateItemsToSpawn();
            int spawnedCount = 0;

            for (int attempts = 0; spawnedCount < itemsToSpawn && attempts < maxAttemptsForPoint; attempts++)
            {
                var pos = PointGenerator.GeneratePoint(_level, room);
                if (!Point.CheckPoint(pos)) { break; }
                if (IsBlockingEntry(room, pos) || !CheckMinRangeBetweenItems(room, pos))
                {
                    continue;
                }

                var type = GetRandomItemType(itemTypeCost);
                if (type is null) { continue; }

                itemTypeCost[type.Value] = Math.Max(0, itemTypeCost[type.Value] - costReductionStep);

                var item = new ItemBuilderWithDifficulty()
                    .SetDifficultyFactor(difficultyFactor)
                    .SetType(type.Value)
                    .SetPosition(pos)
                    .Build();

                room.Items.Add((Item)item);
                spawnedCount++;
                attempts = 0;
            }
        }
        AdjustFoodCount(difficultyFactor);
    }


    /// <summary>
    /// Calculates distance betweet items.
    /// Distance should be more or equal to minRangeBetweenItems.
    /// </summary>
    /// <param name="room">Room for checking.</param>
    /// <param name="pos">Position in room for checking.</param>
    /// <returns>
    /// True if distance between position
    /// and all other items in room more or equal to MinRangeBetweenItems (defines in LevelOptions).
    /// </returns>
    private static bool CheckMinRangeBetweenItems(Room room, Point pos)
    {
        return room.Items.All(item =>
                    Math.Abs(item.Point.X - pos.X) >= LevelOptions.MinRangeBetweenItems &&
                    Math.Abs(item.Point.Y - pos.Y) >= LevelOptions.MinRangeBetweenItems);
    }


    /// <summary>
    /// Calculates how much items should be spawned in room.
    /// Value depends on current level number and const MaxItemsPerRoom (defines in LevelOptions).
    /// </summary>
    /// <returns>Number of items to spawn.</returns>
    private static int CalculateItemsToSpawn()
    {
        int spawnChance = Math.Clamp(LevelOptions.ItemSpawnChance, 0, 100);
        int baseChance = Math.Max(0, spawnChance - _level!.LevelNumber);
        int maxPossible = LevelOptions.MaxItemsPerRoom;
        int averageSpawn = baseChance * maxPossible / 100;

        return Randomizer.Next(averageSpawn, maxPossible + 1);
    }


    /// <summary>
    /// Spawns extra food if game is easy.
    /// Adds extra food if difficulty factor is less then base value.
    /// </summary>
    /// <param name="difficultyFactor">
    /// Current difficulty value.
    /// </param>
    private static void AdjustFoodCount(float difficultyFactor)
    {
        if (difficultyFactor >= BalanceOptions.BaseDifficulty) return;

        var difficultyImpact = Math.Round((1 - difficultyFactor) * 10);
        var extraFood = (int)Math.Clamp(difficultyImpact, 0, 3);

        // List of room with free item slots.
        var roomList = _level!.Sequence.Where(room => room.Items.Count < LevelOptions.MaxItemsPerRoom).ToList();

        foreach (var room in roomList.OrderBy(_ => Randomizer.Next()))
        {
            if (extraFood <= 0) return;
            for (int attempts = 0; attempts < maxAttemptsForPoint; attempts++)
            {
                var pos = PointGenerator.GeneratePoint(_level, room);
                if (!Point.CheckPoint(pos)) { break; }
                if (IsBlockingEntry(room, pos) || !CheckMinRangeBetweenItems(room, pos))
                {
                    continue;
                }
                var item = new ItemBuilderWithDifficulty()
                    .SetDifficultyFactor(difficultyFactor)
                    .SetType(ItemType.Food)
                    .SetPosition(pos)
                    .Build();

                room.Items.Add((Item)item);
                extraFood--;
                attempts = 0;
                break;
            }
        }
    }


    /// <summary>
    /// Gets random item type to spawn in room depends on type's cost.
    /// Checks if the room already have another weapon, if so return treasure type.
    /// </summary>
    /// <param name="availableTypesCosts">Array of pairs ItemType/cost.</param>
    /// <param name="room">Current room.</param>
    /// <returns>Item type to spawn.</returns>
    private static ItemType? GetRandomItemType(Dictionary<ItemType, int> itemTypeCost)
    {
        int totalCost = itemTypeCost.Sum(pair => pair.Value);
        if (totalCost <= 0) return null;
        int randomCost = Randomizer.Next(totalCost);
        int currentCost = 0;

        foreach (var currentType in itemTypeCost.OrderByDescending(pair => pair.Value))
        {
            currentCost += currentType.Value;
            if (randomCost < currentCost)
            {
                return currentType.Key;
            }
        }
        return null;
    }


    /// <summary>
    /// Spawns enemies in every room in current level except start room.
    /// </summary>
    /// <param name="difficultyFactor">
    /// Current difficulty value.
    /// Effects on enemy's count, enemy's characteristics.
    /// </param>
    private static void SpawnEnemies(float difficultyFactor)
    {
        var enemyTypeCost = _baseEnemyCosts;

        var adjustedCost = AdjustCosts(enemyTypeCost, difficultyFactor);

        foreach (var room in _level!.Sequence.OrderBy(_ => Randomizer.Next()))
        {
            if (room == _level.Sequence[_level.StartRoom]) continue;

            int enemiesToSpawn = CalculateEnemiesToSpawn(difficultyFactor);
            int spawnedCount = 0;

            for (int attempts = 0; spawnedCount < enemiesToSpawn && attempts < maxAttemptsForPoint; attempts++)
            {
                var pos = PointGenerator.GeneratePoint(_level, room);
                if (!Point.CheckPoint(pos)) break;

                var type = GetRandomEnemyType(adjustedCost, room);
                if (type is null) continue;

                var enemy = new FighterBuilderWithDifficulty()
                    .SetDifficultyFactor(difficultyFactor)
                    .SetType(type.Value)
                    .SetPosition(pos)
                    .Build();

                _level.Enemies.Add((Enemy)enemy);
                spawnedCount++;
                attempts = 0;
            }
            if (spawnedCount < LevelOptions.MaxEnemiesPerRoom)
            {
                SpawnMimic(room);
            }
        }
    }


    /// <summary>
    /// Calculates how much enemies should be spawned in room.
    /// Value depends on current level number and const MaxEnemiesPerRoom (defines in LevelOptions).
    /// </summary>
    /// <returns>Number of enemies to spawn.</returns>
    private static int CalculateEnemiesToSpawn(float difficultyFactor)
    {
        int currentLevel = Math.Clamp(_level!.LevelNumber, 1, GameOptions.WinCondition);
        int maxLevel = GameOptions.WinCondition;
        int maxEnemiesCount = LevelOptions.MaxEnemiesPerRoom;
        int spawnChance = Math.Clamp(LevelOptions.EnemySpawnChance, 0, 100);

        float levelProgress = currentLevel / (float)maxLevel;
        float levelFactor = (float)Math.Pow(levelProgress, 0.6f);
        float enemyCount = 1 + (maxEnemiesCount) * levelFactor * (spawnChance / 100f);

        // Applying difficulty factor
        enemyCount *= difficultyFactor;

        int minCount = (int)enemyCount;
        if (Randomizer.NextDouble() < enemyCount - minCount)
            minCount++;

        return Math.Min(minCount, maxEnemiesCount);
    }


    /// <summary>
    /// Adjust current costs of enemies to spawn.
    /// Values calculates on current level.
    /// </summary>
    /// <param name="enemyTypeCost">Basic costs of enemies.</param>
    /// <returns>New dictionary of each EnemyType and new cost.</returns> 
    private static Dictionary<EnemyType, int> AdjustCosts(Dictionary<EnemyType, int> enemyTypeCost, float difficultyFactor)
    {
        var baseDifficulty = BalanceOptions.BaseDifficulty;
        difficultyFactor = Math.Clamp(difficultyFactor, BalanceOptions.MinDifficulty, BalanceOptions.MaxDifficulty);

        if (difficultyFactor == baseDifficulty) return enemyTypeCost;

        int minCost = 1;
        int maxCost = enemyTypeCost.Values.Max() + 20;
        var averageCost = enemyTypeCost.Values.Average();

        return enemyTypeCost.ToDictionary
            (
                pair => pair.Key,
                pair =>
                    {
                        var baseCost = pair.Value;
                        var newCost = pair.Value;

                        // Adjust cost for weak enemies
                        if (baseCost > averageCost)
                        {
                            newCost = difficultyFactor > baseDifficulty
                                    ? (int)Math.Round(baseCost / difficultyFactor)
                                    : (int)Math.Round(baseCost * (2 - difficultyFactor));
                        }
                        // Adjust cost for strong enemies
                        else if (baseCost < averageCost)
                        {
                            newCost = (int)Math.Round(baseCost * difficultyFactor);
                        }
                        // No cost adjustment if enemy has average strength
                        return Math.Clamp(newCost, minCost, maxCost);
                    }
            );
    }


    /// <summary>
    /// Gets random enemy type to spawn in room depends on type's cost.
    /// </summary>
    /// <param name="enemyTypeCost">Array of pairs EnemyType/cost.</param>
    /// <param name="room">Current room.</param>
    /// <returns>Enemy type to spawn.</returns>
    private static EnemyType? GetRandomEnemyType(Dictionary<EnemyType, int> enemyTypeCost, Room room)
    {
        int totalCost = enemyTypeCost.Sum(pair => pair.Value);
        if (totalCost <= 0) return null;
        int randomCost = Randomizer.Next(totalCost);
        int currentCost = 0;

        foreach (var currentType in enemyTypeCost.OrderByDescending(pair => pair.Value))
        {
            currentCost += currentType.Value;
            if (randomCost < currentCost)
            {
                return currentType.Key;
            }
        }
        return null;
    }


    /// <summary>
    /// Spawn mimic in current room
    /// if random number is lower then EnemySpawnChance (defines in LevelOptions).
    /// </summary>
    /// <param name="room">Current room.</param>
    private static void SpawnMimic(Room room)
    {
        if (Randomizer.Next(100) > LevelOptions.EnemySpawnChance) return;

        for (int attempts = 0; attempts < maxAttemptsForPoint; attempts++)
        {
            var pos = PointGenerator.GeneratePoint(_level!, room);
            if (!Point.CheckPoint(pos)) { return; }
            if (IsBlockingEntry(room, pos)) { continue; }

            var enemy = new BasicFighterBuilder()
                    .SetType(EnemyType.Mimic)
                    .SetPosition(pos)
                    .Build();

            _level!.Enemies.Add((Enemy)enemy);
            return;
        }
    }


    /// <summary>
    /// Spawns doors and keys in cuurent level.
    /// Checks if level is pathable.
    /// </summary>
    private static void SpawnDoors()
    {
        for (int i = 0; i < maxAttemptsForRoom; i++)
        {
            GenerateDoorsAndKeys();
            if (CheckColorDoors()) { break; }
            RemoveDoorsAndKeys();
        }
    }


    /// <summary>
    /// Generates pairs of doors and keys of allowed colors.
    /// </summary>
    private static void GenerateDoorsAndKeys()
    {
        var usedColors = GenerateDoors();
        if (usedColors.Count == 0) { return; }
        GenerateKeys(usedColors);
    }


    /// <summary>
    /// Generates doors in current level.
    /// </summary>
    /// <returns>List of used colors for creating paired keys.</returns>
    private static List<MapColor> GenerateDoors()
    {
        var availableColors = ItemOptions.AllowedColors.OrderBy(_ => Randomizer.Next()).ToList();
        List<MapColor> usedColors = [];

        foreach (var room in _level!.Sequence)
        {
            if (room == _level!.Sequence[_level.StartRoom]) { continue; }

            foreach (var entry in room.Entries)
            {
                if (availableColors.Count == 0) { break; }

                if (LevelOptions.DoorSpawnChance < Randomizer.Next(100)) { continue; }

                var colorIndex = Randomizer.Next(availableColors.Count);
                var doorColor = availableColors[colorIndex];
                usedColors.Add(doorColor);
                availableColors.Remove(doorColor);

                var door = new Door(entry.Value, doorColor);
                room.Doors.Add(entry.Key, door);
            }
        }

        return usedColors;
    }


    private static void GenerateKeys(List<MapColor> usedColors)
    {
        var availableRoomsPerColor = CollectRoomsForKeys(usedColors);

        foreach (var colorRoom in availableRoomsPerColor)
        {
            var color = colorRoom.Key;
            var availableRooms = colorRoom.Value.ToList();

            if (availableRooms.Count > 0)
            {
                var keyRoom = GetRandomRoom(availableRooms);
                if (keyRoom is null) { continue; }

                Point point = Point.Base;

                for (int attempts = 0; attempts < maxAttemptsForPoint; attempts++)
                {
                    var newPoint = PointGenerator.GeneratePoint(_level!, keyRoom);
                    if (!Point.CheckPoint(newPoint)) { break; }
                    if (IsBlockingEntry(keyRoom, newPoint)) { continue; }
                    point = newPoint;
                    break;
                }

                if (!Point.CheckPoint(point))
                {
                    var itemToRemove = keyRoom.Items[Randomizer.Next(keyRoom.Items.Count)];
                    point = itemToRemove.Point;
                    keyRoom.Items.Remove(itemToRemove);
                }

                keyRoom.Items.Add(new Key(point, color));
            }
        }
    }


    /// <summary>
    /// Collects pairs of doors and keys of allowed colors.
    /// </summary>
    /// <param name="usedColors">List of used colors for doors.</param>
    /// <returns>Dictionary of MapColor and list of rooms available for spawn.</returns>
    private static Dictionary<MapColor, List<Room>> CollectRoomsForKeys(List<MapColor> usedColors)
    {
        var availableRoomsPerColor = new Dictionary<MapColor, List<Room>>();

        foreach (var color in usedColors)
        {
            var visited = new HashSet<Room>();
            var neighbors = new Queue<Room>();

            neighbors.Enqueue(_level!.Sequence[_level.StartRoom]);
            visited.Add(_level.Sequence[_level.StartRoom]);

            while (neighbors.Count > 0)
            {
                var currentRoom = neighbors.Dequeue();

                foreach (var connection in currentRoom.Connections)
                {
                    if (currentRoom.Doors.TryGetValue(connection.Key, out Door? door)
                        && door.Color == color) { continue; }

                    var connectedRoomDirection = connection.Value.Connections.FirstOrDefault(x => x.Value == currentRoom);

                    if (connection.Value.Doors.TryGetValue(connectedRoomDirection.Key, out var secondDoor)
                        && secondDoor.Color == color) { continue; }

                    if (!visited.Contains(connection.Value))
                    {
                        neighbors.Enqueue(connection.Value);
                        visited.Add(connection.Value);
                    }
                }
            }
            availableRoomsPerColor[color] = [];
            availableRoomsPerColor[color].AddRange(visited);
        }

        return availableRoomsPerColor;
    }

    /// <summary>
    /// Select random room from available list by their cost.
    /// </summary>
    /// <param name="availableRoomsCosts">List of available rooms for key spawn.</param>
    /// <returns>Room available for spawing key, null if can't find available room.</returns>
    private static Room? GetRandomRoom(List<Room> availableRooms)
    {
        int cost = 10;
        int stepCost = 10;

        var availableRoomsCosts = new Dictionary<Room, int>();

        foreach (var room in availableRooms)
        {
            availableRoomsCosts[room] = cost;
            cost += stepCost;
        }

        int totalCost = availableRoomsCosts.Sum(pair => pair.Value);

        if (totalCost <= 0) return null;

        int randomCost = Randomizer.Next(totalCost);
        int currentCost = 0;

        foreach (var currentType in availableRoomsCosts.OrderByDescending(pair => pair.Value))
        {
            currentCost += currentType.Value;
            var room = currentType.Key;
            if (randomCost < currentCost)
            {
                return currentType.Key;
            }
        }
        return null;
    }


    /// <summary>
    /// Checks current level for correct generation of doors and keys using BFS method.
    /// </summary>
    /// <returns>True if level is pathable, false otherwise.</returns>
    private static bool CheckColorDoors()
    {
        var startRoom = _level!.Sequence[_level.StartRoom];
        Queue<Room> neighbors = [];
        HashSet<Room> visited = [];
        HashSet<MapColor> foundKeys = [];

        neighbors.Enqueue(startRoom);
        visited.Add(startRoom);

        while (neighbors.Count > 0)
        {
            Room currentRoom = neighbors.Dequeue();

            foundKeys.UnionWith(currentRoom.Items.OfType<Key>().Select(key => key.Color));

            foreach (var connection in currentRoom.Connections)
            {
                var nextRoom = connection.Value;
                var direction = connection.Key;

                if (currentRoom.Doors.TryGetValue(direction, out var door)
                    && !foundKeys.Contains(door.Color)) { continue; }

                Direction? oppositeDirection = connection.Value.Connections.FirstOrDefault(nextRoom => nextRoom.Value == currentRoom).Key;

                if (oppositeDirection.HasValue
                    && nextRoom.Doors.TryGetValue(oppositeDirection.Value, out var backDoor)
                    && !foundKeys.Contains(backDoor.Color)) { continue; }


                if (!visited.Contains(nextRoom))
                {
                    neighbors.Enqueue(nextRoom);
                    visited.Add(nextRoom);
                }
            }
        }
        return visited.Count == _level.Sequence.Count;
    }

    /// <summary>
    /// Removes all doors and keys in current level.
    /// </summary>
    private static void RemoveDoorsAndKeys()
    {
        _level!.Sequence.ForEach(room => room.Doors.Clear());
        _level.Sequence.ForEach(room => room.Items.RemoveAll(item => item is Key));
    }
}