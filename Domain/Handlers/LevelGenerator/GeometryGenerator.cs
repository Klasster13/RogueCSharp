using Rogue.Domain.Entities;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.LevelGenerator;

public static class GeometryGenerator
{
    private static Level? _level;

    public static void GenerateLevel(Level level)
    {
        _level = level;

        do
        {
            GenerateRooms();
            GenerateMainConnections();
            GenerateSecondaryConnections();
            if (CheckConnections())
            {
                break;
            }
            _level.Matrix.Clear();
            _level.Sequence.Clear();
        } while (true);
        GenerateEntries();
        GenerateCorridors();
        GenerateStartRoom();
    }
    private static void GenerateStartRoom()
    {
        _level!.StartRoom = Randomizer.Next(_level.Sequence.Count);
    }

    private static void GenerateRooms()
    {
        for (int i = 0; i < LevelOptions.RoomsPerSide + 2; i++)
        {
            _level!.Matrix.Add([]);
            for (int j = 0; j < LevelOptions.RoomsPerSide + 2; j++)
            {
                _level.Matrix[i].Add(null);
            }
        }

        int roomsCount = 0;
        while (roomsCount < 3)
        {
            int roomNumber = 0;
            for (int y = 1; y < LevelOptions.RoomsPerSide + 1; y++)
            {
                for (int x = 1; x < LevelOptions.RoomsPerSide + 1; x++)
                {
                    if (_level!.Matrix[y][x] == null && Randomizer.Next(100) < LevelOptions.RoomSpawnChance)
                    {
                        _level.Matrix[y][x] = new Room(roomNumber);
                        _level.Sequence.Add(_level.Matrix[y][x]!);
                        _level.Matrix[y][x]!.Grid = new(y, x);
                        roomsCount++;
                    }
                    roomNumber++;
                }
            }
        }
        _level!.Sequence.Sort((left, right) => left.Number.CompareTo(right.Number));
    }

    private static void GenerateMainConnections()
    {
        for (int y = 1; y < LevelOptions.RoomsPerSide + 1; y++)
        {
            for (int x = 1; x < LevelOptions.RoomsPerSide + 1; x++)
            {
                if (_level!.Matrix[y][x] != null)
                {
                    if (_level.Matrix[y - 1][x] != null)
                    {
                        _level.Matrix[y][x]!.Connections[Direction.Top] = _level.Matrix[y - 1][x]!;
                    }
                    if (_level.Matrix[y][x + 1] != null)
                    {
                        _level.Matrix[y][x]!.Connections[Direction.Right] = _level.Matrix[y][x + 1]!;
                    }
                    if (_level.Matrix[y + 1][x] != null)
                    {
                        _level.Matrix[y][x]!.Connections[Direction.Bottom] = _level.Matrix[y + 1][x]!;
                    }
                    if (_level.Matrix[y][x - 1] != null)
                    {
                        _level.Matrix[y][x]!.Connections[Direction.Left] = _level.Matrix[y][x - 1]!;
                    }
                }
            }
        }
    }

    private static void GenerateSecondaryConnections()
    {
        for (int y = 0; y < _level!.Sequence.Count - 1; y++)
        {
            Room cur = _level.Sequence[y];
            Room next = _level.Sequence[y + 1];

            if (cur.Grid.Y == next.Grid.Y && !next.Connections.ContainsKey(Direction.Left))
            {
                cur.Connections[Direction.Right] = next;
                next.Connections[Direction.Left] = cur;
            }
            else if (cur.Grid.Y - next.Grid.Y == -1 && !cur.Connections.ContainsKey(Direction.Bottom))
            {
                if (cur.Grid.X < next.Grid.X && !next.Connections.ContainsKey(Direction.Left))
                {
                    cur.Connections[Direction.Bottom] = next;
                    next.Connections[Direction.Left] = cur;
                }
                else if (cur.Grid.X > next.Grid.X && !next.Connections.ContainsKey(Direction.Right))
                {
                    cur.Connections[Direction.Bottom] = next;
                    next.Connections[Direction.Right] = cur;
                }
                else if (cur.Grid.X > cur.Grid.X && !cur.Connections.ContainsKey(Direction.Bottom) && y < _level.Sequence.Count - 2)
                {
                    cur.Connections[Direction.Bottom] = _level.Sequence[y + 2];
                    _level.Sequence[y + 2].Connections[Direction.Right] = cur;
                }
            }
            else if (cur.Grid.Y - next.Grid.Y == -2 && !next.Connections.ContainsKey(Direction.Top))
            {
                cur.Connections[Direction.Bottom] = next;
                next.Connections[Direction.Top] = cur;
            }
        }
    }

    private static void GenerateEntries()
    {
        int x, y;
        foreach (var room in _level!.Sequence)
        {
            if (room.Connections.ContainsKey(Direction.Top))
            {
                y = room.TopLeft.Y;
                x = Randomizer.Next(room.BotRight.X - room.TopLeft.X - 1) + 1 + room.TopLeft.X;
                room.Entries[Direction.Top] = new Point(y, x);
            }
            if (room.Connections.ContainsKey(Direction.Right))
            {
                y = Randomizer.Next(room.BotRight.Y - room.TopLeft.Y - 1) + 1 + room.TopLeft.Y;
                x = room.BotRight.X;
                room.Entries[Direction.Right] = new Point(y, x);
            }
            if (room.Connections.ContainsKey(Direction.Bottom))
            {
                y = room.BotRight.Y;
                x = Randomizer.Next(room.BotRight.X - room.TopLeft.X - 1) + 1 + room.TopLeft.X;
                room.Entries[Direction.Bottom] = new Point(y, x);
            }
            if (room.Connections.ContainsKey(Direction.Left))
            {
                y = Randomizer.Next(room.BotRight.Y - room.TopLeft.Y - 1) + 1 + room.TopLeft.Y;
                x = room.TopLeft.X;
                room.Entries[Direction.Left] = new Point(y, x);
            }
        }
    }

    private static void GenerateCorridors()
    {
        foreach (var room in _level!.Sequence)
        {
            if (room.Connections.TryGetValue(Direction.Right, out Room? right) && right.Connections.TryGetValue(Direction.Left, out Room? left) && left == room)
            {
                GenerateHorizontalCorridor(room, right);
            }
            if (room.Connections.TryGetValue(Direction.Bottom, out Room? bottom))
            {
                int yGridDiff = room.Grid.Y - bottom.Grid.Y;
                int xGridDiff = room.Grid.X - bottom.Grid.X;

                if (yGridDiff == -1 && xGridDiff > 0)
                {
                    GenerateLeftTurnCorridor(room, bottom);
                }
                else if (yGridDiff == -1 && xGridDiff < 0)
                {
                    GenerateRightTurnCorridor(room, bottom);
                }
                else GenerateVerticalCorridor(room, bottom);
            }
        }
    }

    private static void GenerateHorizontalCorridor(Room leftRoom, Room rightRoom)
    {
        Corridor corridor = new(CorridorType.Horizontal);
        corridor.Points.Add(leftRoom.Entries[Direction.Right]);

        int minX = leftRoom.Entries[Direction.Right].X;
        int maxX = rightRoom.Entries[Direction.Left].X;

        for (int i = 1; i < LevelOptions.RoomsPerSide + 1; i++)
        {
            if (_level!.Matrix[i][leftRoom.Grid.X] != null && i != leftRoom.Grid.Y)
            {
                minX = int.Max(_level.Matrix[i][leftRoom.Grid.X]!.BotRight.X, minX);
            }
        }

        for (int i = 1; i < LevelOptions.RoomsPerSide + 1; i++)
        {
            if (_level!.Matrix[i][rightRoom.Grid.X] != null && i != rightRoom.Grid.Y)
            {
                maxX = int.Min(_level.Matrix[i][rightRoom.Grid.X]!.TopLeft.X, maxX);
            }
        }

        int centerX = Randomizer.Next(maxX - minX - 1) + 1 + minX;
        corridor.Points.Add(new Point(leftRoom.Entries[Direction.Right].Y, centerX));
        corridor.Points.Add(new Point(rightRoom.Entries[Direction.Left].Y, centerX));
        corridor.Points.Add(rightRoom.Entries[Direction.Left]!);
        _level!.Corridors.Add(corridor);
    }

    private static void GenerateLeftTurnCorridor(Room topRoom, Room botLeftRoom)
    {
        Corridor corridor = new(CorridorType.LeftTurn);
        corridor.Points.Add(topRoom.Entries[Direction.Bottom]);

        Point turnPos = new(botLeftRoom.Entries[Direction.Right].Y, topRoom.Entries[Direction.Bottom]!.X);

        corridor.Points.Add(turnPos);
        corridor.Points.Add(botLeftRoom.Entries[Direction.Right]);
        _level!.Corridors.Add(corridor);
    }

    private static void GenerateRightTurnCorridor(Room topRoom, Room botRighttRoom)
    {
        Corridor corridor = new(CorridorType.RightTurn);
        corridor.Points.Add(topRoom.Entries[Direction.Bottom]);

        Point turnPos = new(botRighttRoom.Entries[Direction.Left].Y, topRoom.Entries[Direction.Bottom].X);

        corridor.Points.Add(turnPos);
        corridor.Points.Add(botRighttRoom.Entries[Direction.Left]);
        _level!.Corridors.Add(corridor);
    }

    private static void GenerateVerticalCorridor(Room topRoom, Room bottomtRoom)
    {
        Corridor corridor = new(CorridorType.Vertical);
        corridor.Points.Add(topRoom.Entries[Direction.Bottom]);

        int minY = topRoom.Entries[Direction.Bottom].Y;
        int maxY = bottomtRoom.Entries[Direction.Top].Y;

        for (int j = 1; j < LevelOptions.RoomsPerSide + 1; j++)
        {
            if (_level!.Matrix[topRoom.Grid.Y][j] != null)
            {
                minY = int.Max(_level.Matrix[topRoom.Grid.Y][j]!.BotRight.Y, minY);
            }
        }

        for (int j = 1; j < LevelOptions.RoomsPerSide + 1; j++)
        {
            if (_level!.Matrix[bottomtRoom.Grid.Y][j] != null)
            {
                maxY = int.Min(_level.Matrix[bottomtRoom.Grid.Y][j]!.TopLeft.Y, maxY);
            }
        }

        int centerY = Randomizer.Next(maxY - minY - 1) + 1 + minY;
        corridor.Points.Add(new Point(centerY, topRoom.Entries[Direction.Bottom].X));
        corridor.Points.Add(new Point(centerY, bottomtRoom.Entries[Direction.Top].X));
        corridor.Points.Add(bottomtRoom.Entries[(int)Direction.Top]);
        _level!.Corridors.Add(corridor);
    }

    private static bool CheckConnections()
    {
        Queue<Room> checkConnections = [];
        HashSet<Room> visited = [];

        checkConnections.Enqueue(_level!.Sequence[0]);
        visited.Add(_level!.Sequence[0]);

        while (checkConnections.Count > 0)
        {
            Room current = checkConnections.Dequeue();
            foreach (Room room in current.Connections.Values)
            {
                if (!visited.Contains(room))
                {
                    checkConnections.Enqueue(room);
                    visited.Add(room);
                }
            }
        }

        return visited.Count == _level.Sequence.Count;
    }
}
