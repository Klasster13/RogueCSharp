using Rogue.Common.Enums;

namespace Rogue.Domain.Entities;

public class Door(Point pos, MapColor color = MapColor.Red) : Entity(pos, MapSymbol.Door)
{
    public MapColor Color { get; set; } = color;
    private bool isOpened = false;
    public bool IsOpened
    {
        get => isOpened;
        set
        {
            base.Symbol = MapSymbol.Corridor;
            isOpened = value;
        }
    }
    public override string Name => Color + " door";
}
