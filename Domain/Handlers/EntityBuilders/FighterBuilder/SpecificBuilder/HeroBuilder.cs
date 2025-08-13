using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Handlers.EntityBuilders.FighterBuilder;
using Rogue.Domain.Options;

namespace Rogue.Domain.Handlers.EntityBuilders.FighterBuilder.SpecificBuilder;

public class HeroBuilder : CustomFighterBuilder
{
    protected int _maxHP = PlayerOptions.StartMaxHP;
    protected int _level = 1;
    protected int _experience = 0;
    protected Weapon? _weapon = null;

    public HeroBuilder SetMaxHP(int value) { _maxHP = value; return this; }
    public HeroBuilder SetHeroLevel(int value) { _level = value; return this; }
    public HeroBuilder SetExperience(int value) { _experience = value; return this; }
    public HeroBuilder SetWeapon(Weapon weapon) { _weapon = weapon; return this; }


    public override Hero Build()
    {
        return new Hero(_pos, _maxHP, _health, _strength, _dexterity, _speed, _experience, _level, _weapon);
    }
}
