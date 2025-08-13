using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Item.SpecificItem;

public class Weapon : Item
{
    public WeaponType WeaponType { get; private set; }
    public int Strength { get; set; }
    protected string _customName;
    public override string Name => $"+{Strength} {((string.IsNullOrWhiteSpace(_customName)) ? WeaponType : _customName)}";


    public Weapon(Point pos, WeaponType? type = null, string? name = null, int str = 0) : base(pos, MapSymbol.Weapon, ItemType.Weapon)
    {
        WeaponType = type ?? GetRandomWeaponType();
        _customName = string.IsNullOrWhiteSpace(name) ? Enum.GetName(WeaponType)! : name;
        Strength = str > 0 ? str : (int)WeaponType;


        static WeaponType GetRandomWeaponType()
        {
            var values = Enum.GetValues<WeaponType>();
            var type = values[Randomizer.Next(values.Length)];

            return type;
        }
    }
}
