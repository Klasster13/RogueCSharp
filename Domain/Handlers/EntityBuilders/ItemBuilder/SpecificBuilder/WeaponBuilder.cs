using Rogue.Domain.Entities.Item.SpecificItem;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Handlers.EntityBuilders.ItemBuilder.SpecificBuilder;

public class WeaponBuilder : ItemBuilder
{
    protected WeaponType _weaponType;
    protected string? _name;
    protected int _strength;

    public WeaponBuilder SetWeaponType(WeaponType value) { _weaponType = value; return this; }
    public WeaponBuilder SetName(string value) { _name = value; return this; }
    public WeaponBuilder SetStrength(int value) { _strength = value; return this; }
    public override Weapon Build() { return new Weapon(_pos, _weaponType, _name, _strength); }
}
