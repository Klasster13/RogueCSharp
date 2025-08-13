using Rogue.Common.Enums;
using Rogue.Domain.Entities;

namespace Rogue.Domain.Handlers.EntityBuilders;

public abstract class BasicObjectBuilder
{
    protected Point _pos = new();
    protected MapSymbol _symbol;

    public BasicObjectBuilder SetPosition(Point value) { _pos = value; return this; }
    public BasicObjectBuilder SetSymbol(MapSymbol value) { _symbol = value; return this; }
    public abstract Entity Build();
}
