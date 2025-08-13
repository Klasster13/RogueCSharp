using Rogue.Common.Enums;

namespace Rogue.Domain.Entities;

public class Exit(Point pos) : Entity(pos, MapSymbol.Exit)
{
    public override string Name => "Exit to next level.";
}
