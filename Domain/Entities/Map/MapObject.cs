using Rogue.Common.Enums;

namespace Rogue.Domain.Entities.Map;

public class MapObject(MapSymbol symbol = MapSymbol.Empty, MapColor fontColor = MapColor.White, MapColor backgroundColor = MapColor.Black)
{
    public bool IsVisible { get; set; } = false;
    public bool IsExplored { get; set; } = false;
    public MapSymbol MapSymbol { get; set; } = symbol;
    public MapColor FontColor { get; set; } = fontColor;
    public MapColor BackgroundColor { get; set; } = backgroundColor;
}
