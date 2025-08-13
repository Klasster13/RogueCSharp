using Rogue.Common.Enums;
using Rogue.DataLayer.Models;
using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Entities.LevelComponents;
using Rogue.Domain.Entities.Map;
using Rogue.Domain.Options;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.PlayerService;

namespace Rogue.Domain.Services.MapService.Impl;

public class MapService(IPlayerService playerService, ILevelService levelService) : IMapService
{
    protected readonly ILevelService _levelService = levelService;
    protected readonly IPlayerService _playerService = playerService;
    protected Map _map = new();

    private static readonly HashSet<MapSymbol> _terrainSymbols =
        [
            MapSymbol.HorWall,
            MapSymbol.VerWall,
            MapSymbol.Corner,
            MapSymbol.RoomFloor
        ];

    private static (MapColor, MapColor) GetMapColorPair(MapSymbol symbol)
    {
        return symbol switch
        {
            MapSymbol.Hero => (MapColor.Blue, MapColor.Black),
            MapSymbol.Zombie => (MapColor.Green, MapColor.Black),
            MapSymbol.Vampire => (MapColor.Red, MapColor.Black),
            MapSymbol.Ghost => (MapColor.White, MapColor.Black),
            MapSymbol.Ogre => (MapColor.Yellow, MapColor.Black),
            MapSymbol.SnakeMage => (MapColor.White, MapColor.Black),
            MapSymbol.Mimic => (MapColor.White, MapColor.Black),

            MapSymbol.Food
            or MapSymbol.Potion
            or MapSymbol.Scroll
            or MapSymbol.Weapon
            or MapSymbol.Treasure => (MapColor.White, MapColor.Black),

            MapSymbol.Exit => (MapColor.Green, MapColor.Green),
            MapSymbol.Corridor => (MapColor.Cyan, MapColor.Cyan),

            MapSymbol.VerWall
            or MapSymbol.HorWall
            or MapSymbol.Corner => (MapColor.Cyan, MapColor.Black),

            _ => (MapColor.White, MapColor.Black)
        };
    }


    public void ClearMap() => _map = new();
    public void StopGame() => ClearMap();

    public List<List<MapObject>> GetMap()
    {
        Map visibleMap = new();
        var originalMap = _map.GetMap();
        for (int y = 0; y < LevelOptions.Height; y++)
        {
            for (int x = 0; x < LevelOptions.Width; x++)
            {
                var cell = originalMap[y][x];
                if (cell.IsVisible)
                {
                    visibleMap.SetMapCell(y, x, cell.MapSymbol, cell.FontColor, cell.BackgroundColor);
                }
                else if (cell.IsExplored)
                {
                    MapSymbol symbol = MapSymbol.RoomFloor;
                    MapColor font = MapColor.Grey;
                    MapColor back = MapColor.Black;

                    if (_terrainSymbols.Contains(cell.MapSymbol))
                    {
                        symbol = cell.MapSymbol;
                    }
                    else if (_levelService.IsInsideCorridor(new(y, x)))
                    {
                        if (cell.MapSymbol == MapSymbol.Door)
                        {
                            symbol = cell.MapSymbol;
                            font = MapColor.Black;
                        }
                        else
                        {
                            symbol = MapSymbol.Corridor;
                        }
                        back = MapColor.Grey;
                    }


                    visibleMap.SetMapCell(y, x, symbol, font, back);
                }
            }
        }
        return visibleMap.GetMap();
    }

    public void SetMapSymbol(Point pos, MapSymbol symbol)
    {
        (MapColor fontColor, _) = GetMapColorPair(symbol);
        _map.SetSymbol(pos, symbol);
        _map.SetFontColor(pos, fontColor);
    }

    public void MoveMapSymbol(Point oldPos, Point newPos)
    {
        MapSymbol newSymbol = _map.GetSymbol(oldPos);
        (MapColor fontColor, _) = GetMapColorPair(newSymbol);
        RemoveMapSymbol(oldPos);
        _map.SetSymbol(newPos, newSymbol);
        _map.SetFontColor(newPos, fontColor);
    }


    public MapSymbol GetMapSymbolFromLevel(Point pos)
    {
        Level level = _levelService.GetCurrentLevel();

        if (level.Exit.Point == pos) { return level.Exit.Symbol; }

        foreach (var enemy in level.Enemies)
        {
            if (enemy.Point == pos)
            {
                return enemy.Symbol;
            }
        }

        int outsideRoom = 0;
        foreach (var room in level.Sequence)
        {
            if (!_levelService.IsInsideRoom(pos))
            {
                outsideRoom++;
                continue;
            }

            foreach (var door in room.Doors.Values)
            {
                if (door.Point == pos)
                {
                    return door.Symbol;
                }
            }
            foreach (var item in room.Items)
            {
                if (item.Point == pos)
                {
                    return item.Symbol;
                }
            }
        }

        return (outsideRoom == level.Sequence.Count) ? MapSymbol.Corridor : MapSymbol.RoomFloor;
    }


    public MapSymbol GetMapSymbol(Point pos) => _map.GetSymbol(pos);


    public void RemoveMapSymbol(Point point)
    {
        MapSymbol newSymbol = GetMapSymbolFromLevel(point);
        MapColor fontColor;
        if (newSymbol == MapSymbol.Key)
        {
            var item = _levelService.GetItem(point) as Key;
            ArgumentNullException.ThrowIfNull(item);
            fontColor = item.Color;
        }
        else
        {
            (fontColor, _) = GetMapColorPair(newSymbol);
        }
        _map.SetSymbol(point, newSymbol);
        _map.SetFontColor(point, fontColor);
    }


    public void InitMap()
    {
        ClearMap();

        SetRooms();
        SetCorridors();
        SetDoors();
        SetItems();
        SetEnemies();
        SetExit();
        SetHero();
        // Calculate initial FOV after map is fully initialized
        UpdatePlayerFov();
    }


    private void SetRooms()
    {
        foreach (var room in _levelService.GetCurrentLevel().Sequence)
        {
            int y1 = room.TopLeft.Y;
            int x1 = room.TopLeft.X;
            int y2 = room.BotRight.Y;
            int x2 = room.BotRight.X;

            (MapColor font, MapColor back) = GetMapColorPair(MapSymbol.Corner);

            _map.SetMapCell(y1, x1, MapSymbol.Corner, font, back);
            _map.SetMapCell(y1, x2, MapSymbol.Corner, font, back);
            _map.SetMapCell(y2, x2, MapSymbol.Corner, font, back);
            _map.SetMapCell(y2, x1, MapSymbol.Corner, font, back);

            (font, back) = GetMapColorPair(MapSymbol.VerWall);
            for (int y = y1 + 1; y < y2; y++)
            {
                _map.SetMapCell(y, x1, MapSymbol.VerWall, font, back);
                _map.SetMapCell(y, x2, MapSymbol.VerWall, font, back);
            }

            (font, back) = GetMapColorPair(MapSymbol.HorWall);
            for (int x = x1 + 1; x < x2; x++)
            {
                _map.SetMapCell(y1, x, MapSymbol.HorWall, font, back);
                _map.SetMapCell(y2, x, MapSymbol.HorWall, font, back);
            }

            (font, back) = GetMapColorPair(MapSymbol.RoomFloor);
            for (int y = y1 + 1; y < y2; y++)
            {
                for (int x = x1 + 1; x < x2; x++)
                {
                    _map.SetMapCell(y, x, MapSymbol.RoomFloor, font, back);
                }
            }
        }
    }

    private void SetCorridors()
    {
        (MapColor font, MapColor back) = GetMapColorPair(MapSymbol.Corridor);

        foreach (var corridor in _levelService.GetCurrentLevel().Corridors)
        {
            for (int i = 0; i < corridor.Points.Count - 1; i++)
            {
                if (corridor.Points[i].X == corridor.Points[i + 1].X)
                {
                    SetHorLine(corridor.Points[i].X, corridor.Points[i].Y, corridor.Points[i + 1].Y);
                }
                else
                {
                    SetVerLine(corridor.Points[i].Y, corridor.Points[i].X, corridor.Points[i + 1].X);
                }
            }
        }

        void SetHorLine(int x, int startY, int endY)
        {
            int minY = int.Min(startY, endY);
            int maxY = int.Max(startY, endY);

            for (int y = minY; y <= maxY; y++)
            {
                _map.SetMapCell(y, x, MapSymbol.Corridor, font, back);
            }
        }

        void SetVerLine(int y, int startX, int endX)
        {
            int minX = int.Min(startX, endX);
            int maxX = int.Max(startX, endX);

            for (int x = minX; x <= maxX; x++)
            {
                _map.SetMapCell(y, x, MapSymbol.Corridor, font, back);
            }
        }
    }

    private void SetDoors()
    {
        (_, MapColor back) = GetMapColorPair(MapSymbol.Corridor);


        foreach (var room in _levelService.GetCurrentLevel().Sequence)
        {
            foreach (var door in room.Doors.Values)
            {
                if (door.IsOpened) continue;
                _map.SetMapCell(door.Point.Y, door.Point.X, MapSymbol.Door, door.Color, back);
            }
        }
    }

    private void SetItems()
    {
        foreach (var room in _levelService.GetCurrentLevel().Sequence)
        {
            foreach (var item in room.Items)
            {
                if (item is Key key)
                {
                    (_, MapColor backcolorKey) = GetMapColorPair(key.Symbol);
                    _map.SetMapCell(key.Point.Y, key.Point.X, key.Symbol, key.Color, backcolorKey);
                    continue;
                }
                (MapColor font, MapColor back) = GetMapColorPair(item.Symbol);
                _map.SetMapCell(item.Point.Y, item.Point.X, item.Symbol, font, back);
            }
        }
    }

    private void SetEnemies()
    {
        foreach (var enemy in _levelService.GetCurrentLevel().Enemies)
        {
            (MapColor font, MapColor back) = GetMapColorPair(enemy.Symbol);
            if (_levelService.IsInsideCorridor(enemy.Point))
            {
                (_, back) = GetMapColorPair(MapSymbol.Corridor);
            }

            _map.SetMapCell(enemy.Point.Y, enemy.Point.X, enemy.Symbol, font, back);
        }
    }

    private void SetExit()
    {
        Exit exit = _levelService.GetCurrentLevel().Exit!;

        (MapColor font, MapColor back) = GetMapColorPair(exit.Symbol);
        _map.SetMapCell(exit.Point.Y, exit.Point.X, exit.Symbol, font, back);
    }

    private void SetHero()
    {
        Hero hero = _playerService.GetHero();
        (MapColor font, MapColor back) = GetMapColorPair(hero.Symbol);
        if (_levelService.IsInsideCorridor(hero.Point))
        {
            (_, back) = GetMapColorPair(MapSymbol.Corridor);
        }
        _map.SetMapCell(hero.Point.Y, hero.Point.X, hero.Symbol, font, back);
    }

    public void UpdatePlayerFov()
    {
        _map.ResetVisibility();
        var heroPoint = _playerService.GetHero().Point;

        if (_levelService.IsInsideRoom(heroPoint))
        {
            UpdateFovForRoom(heroPoint);
        }
        else
        {
            UpdateFovForCorridor(heroPoint);
        }
    }

    private void UpdateFovForRoom(Point heroPoint)
    {
        Room room = _levelService.GetRoom(heroPoint)!;
        for (int y = room.TopLeft.Y; y <= room.BotRight.Y; y++)
        {
            for (int x = room.TopLeft.X; x <= room.BotRight.X; x++)
            {
                SetCellVisible(new(y, x));
            }
        }
    }

    private void UpdateFovForCorridor(Point heroPoint)
    {
        const int radius = 1;
        var blockingSymbols = new HashSet<MapSymbol>
                {
                    MapSymbol.Corner,
                    MapSymbol.VerWall,
                    MapSymbol.HorWall,
                    MapSymbol.Empty
                };

        for (int y = heroPoint.Y - radius; y <= heroPoint.Y + radius; y++)
        {
            for (int x = heroPoint.X - radius; x <= heroPoint.X + radius; x++)
            {
                var symbol = _map.GetSymbol(new(y, x));
                if (x >= 0 && x < LevelOptions.Width
                    && y >= 0 && y < LevelOptions.Height
                    && !blockingSymbols.Contains(symbol))
                {
                    SetCellVisible(new(y, x));
                }
            }
        }
        CastFovRay(heroPoint);
    }

    private void SetCellVisible(Point pos)
    {
        _map.SetVisible(pos, true);
        _map.SetExplored(pos, true);
    }

    private void CastFovRay(Point start)
    {
        for (int angle = 0; angle < 360; angle += 2) // Increment by 2 for performance (still good coverage)
        {
            double radians = angle * Math.PI / 180;
            float rayDirX = (float)Math.Cos(radians);
            float rayDirY = (float)Math.Sin(radians);

            float rayX = start.X + 0.5f; // Start from center of player's cell
            float rayY = start.Y + 0.5f;

            for (int i = 0; ; i++)
            {
                // Move ray one unit in the direction
                rayX += rayDirX;
                rayY += rayDirY;

                // Convert to map coordinates
                int mapX = (int)rayX;
                int mapY = (int)rayY;

                // Check bounds
                if (mapX < 0 || mapX >= LevelOptions.Width || mapY < 0 || mapY >= LevelOptions.Height)
                {
                    break; // Ray out of bounds
                }

                // Check if this cell is a wall
                Point currentPos = new(mapY, mapX);
                MapSymbol symbol = _map.GetSymbol(currentPos);

                if (((symbol == MapSymbol.HorWall
                    || symbol == MapSymbol.VerWall
                    || symbol == MapSymbol.Corner) && i < 2)
                    || symbol == MapSymbol.Corridor
                    || symbol == MapSymbol.Empty
                    || symbol == MapSymbol.Door)
                {
                    break;
                }
                SetCellVisible(currentPos);
            }
        }
    }

    public MapData GetMapDataForSave()
    {
        var internalMap = _map.GetMap(); // Get the List<List<MapObject>>
        int height = internalMap.Count;
        int width = height > 0 ? internalMap[0].Count : 0;

        List<Point> mapCellDataList = [];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (internalMap[y][x].IsExplored)
                {
                    var point = new Point(y, x);
                    mapCellDataList.Add(point);
                }
            }
        }

        return new MapData
        {
            Width = width,
            Height = height,
            Cells = mapCellDataList
        };
    }

    public bool RestoreFromSave(MapData mapData)
    {
        try
        {
            if (mapData == null || mapData.Cells == null)
            {
                throw new ArgumentException("Map data corrupted. Can't create map from save.");
            }

            // Check if saved dimensions match current options
            if (mapData.Width != LevelOptions.Width || mapData.Height != LevelOptions.Height)
            {
                throw new ArgumentException("Map data size is not match with original.");
            }

            // Initialize map from restored level
            InitMap();

            // Restore explored cells
            foreach (var cell in mapData.Cells)
            {
                _map.SetExplored(cell, true);
            }

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error restoring map state: {ex.Message}");
        }
    }
}