using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item;

public abstract class Item(Point pos, MapSymbol symbol, ItemType type) : Entity(pos, symbol)
{
    public virtual ItemType ItemType { get; private set; } = type;
}
