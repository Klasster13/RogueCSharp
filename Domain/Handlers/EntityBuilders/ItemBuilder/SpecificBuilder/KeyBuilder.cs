using Rogue.Common.Enums;
using Rogue.Domain.Entities.Item.SpecificItem;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder.SpecificBuilder;

public class KeyBuilder : ItemBuilder
{
    protected MapColor _color;

    public KeyBuilder SetColor(MapColor value) { _color = value; return this; }
    public override Key Build() { return new Key(_pos, _color); }
}
