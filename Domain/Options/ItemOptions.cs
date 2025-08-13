using Rogue.Common.Enums;

namespace Rogue.Domain.Options;

public static class ItemOptions
{
    public const int TreasureMaxValue = 15;
    public const int TreasureMinValue = 1;

    public const int PotionMinTime = 10;
    public const int PotionMaxTime = 20;

    public const int PotionMinBuff = 1;
    public const int PotionMaxBuff = 5;

    public const int ScrollMinBuff = 1;
    public const int ScrollMaxBuff = 2;

    public const int WeaponMinPower = 1;
    public const int WeaponMaxPower = 4;

    // Allowed colors for doors and keys
    public static readonly HashSet<MapColor> AllowedColors =
        [
            MapColor.Red,
            MapColor.Yellow,
            MapColor.Blue,
            MapColor.Magenta,
            MapColor.White
        ];
}
