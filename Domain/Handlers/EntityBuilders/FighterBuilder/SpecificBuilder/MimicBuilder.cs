using Rogue.Common.Enums;
using Rogue.Domain.Entities.Fighter.Enemy.SpecificEnemy;
using Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;

namespace Rogue.Domain.Handlers.EntityBuilders.FighterBuilder.SpecificBuilder;

public class MimicBuilder : CustomFighterBuilder
{
    protected MapSymbol _mapSymbol = MapSymbol.Food;

    public MimicBuilder SetMapSymbol(MapSymbol value) { _mapSymbol = value; return this; }

    public override Mimic Build()
    {
        return new Mimic(_pos, _health, _strength, _dexterity, _speed, _aggroRange, _mapSymbol);
    }
}
