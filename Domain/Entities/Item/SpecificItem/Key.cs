using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Key : Item
{
    public MapColor Color { get; set; }
    public override string Name => Color.ToString() + " key";


    public Key(Point pos, MapColor? color = null) : base(pos, MapSymbol.Key, ItemType.Key)
    {
        Color = color ?? MapColor.White;
    }
}
