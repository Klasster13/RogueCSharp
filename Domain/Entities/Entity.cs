using Rogue.Common.Enums;

namespace Rogue.Domain.Entities;

public abstract class Entity(Point pos, MapSymbol symbol)
{
    public virtual Point Point { get; set; } = pos;
    public MapSymbol Symbol { get; set; } = symbol;
    public abstract string Name { get; }
}