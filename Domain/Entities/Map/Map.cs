using Rogue.Common.Enums;
using Rogue.Domain.Options;

namespace Rogue.Domain.Entities.Map;

public class Map
{
    private readonly List<List<MapObject>> _map;


    public Map()
    {
        _map = [];
        for (int i = 0; i < LevelOptions.Height; i++)
        {
            _map.Add([]);
            for (int j = 0; j < LevelOptions.Width; j++)
            {
                _map[i].Add(new MapObject());
            }
        }
    }


    public List<List<MapObject>> GetMap() { return _map; }
    public MapSymbol GetSymbol(Point pos) => _map[pos.Y][pos.X].MapSymbol;
    public void SetSymbol(Point pos, MapSymbol sym) => _map[pos.Y][pos.X].MapSymbol = sym;
    public void SetFontColor(Point pos, MapColor fontColor) => _map[pos.Y][pos.X].FontColor = fontColor;
    public void SetMapCell(int y, int x, MapSymbol symbol, MapColor fontColor, MapColor backColor)
    {
        _map[y][x].MapSymbol = symbol;
        _map[y][x].FontColor = fontColor;
        _map[y][x].BackgroundColor = backColor;
    }
    public void SetVisible(Point pos, bool visible) => _map[pos.Y][pos.X].IsVisible = visible;
    public void SetExplored(Point pos, bool explored) => _map[pos.Y][pos.X].IsExplored = explored;
    public void ResetVisibility() => _map.ForEach(row => row.ForEach(cell => cell.IsVisible = false));
}
