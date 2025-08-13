namespace Rogue.Domain.Entities;

public static class Randomizer
{
    public static int Seed { get; private set; } = new Random().Next(int.MaxValue);

    private static Random _rnd = new(Seed);

    public static int Next() => _rnd.Next();
    public static int Next(int maxValue) => _rnd.Next(maxValue);
    public static int Next(int minValue, int maxValue) => _rnd.Next(minValue, maxValue);
    public static double NextDouble() => _rnd.NextDouble();

    public static int SetNewSeed()
    {
        Seed = new Random().Next(int.MaxValue);
        //Seed = 1390479496;
        _rnd = new Random(Seed);
        return Seed;
    }
    public static int SetNewSeed(int seed)
    {
        Seed = seed;
        _rnd = new Random(Seed);
        return Seed;
    }
}
