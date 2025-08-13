using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Options;

public static class EnemyOptions
{
    public struct Health
    {
        public const int Low = 10;
        public const int Medium = 14;
        public const int High = 18;
    }
    public struct Strength
    {
        public const int Low = 4;
        public const int Medium = 6;
        public const int High = 8;
    }

    public struct Dexterity
    {
        public const int Low = 3;
        public const int Medium = 5;
        public const int High = 7;
    }

    public struct Speed
    {
        public const int Low = 1;
        public const int Medium = 2;
        public const int High = 3;
    }

    public struct AggroRange
    {
        public const int Low = 3;
        public const int Medium = 5;
        public const int High = 7;
    }
}
