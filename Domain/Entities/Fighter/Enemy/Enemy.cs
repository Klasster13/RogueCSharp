using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Entities.Fighter.Enemy;

public abstract class Enemy(Point pos, MapSymbol symbol, EnemyType type) : Fighter(pos, symbol)
{
    public EnemyType EnemyType { get; private set; } = type;
    public virtual int AggroRange { get; set; }
    public override string Name => EnemyType.ToString();
    public virtual int Bounty { get => CalculateBountyReward(); }
    public virtual int XPreward { get => CalculateXPReward(); }


    /// <summary>
    /// Calculates bounty when enemy was killed.
    /// Value depends on enemy's aggroRange, strength, dexterity and health.
    /// </summary>
    /// <returns>Treasure value for killing enemy.</returns>
    protected int CalculateBountyReward()
    {
        const int baseReward = 3;

        double hostilityFactor = AggroRange * 0.3;
        double strengthFactor = Strength * 0.2;
        double agilityFactor = Dexterity * 0.3;
        double healthFactor = MaxHP * 0.1;

        double calculatedDrop = baseReward
            + hostilityFactor
            + strengthFactor
            + healthFactor
            + agilityFactor;


        /// Random factor +-30%
        double randomFactor = 0.7 + Randomizer.NextDouble() * 0.6;
        calculatedDrop *= randomFactor;

        int finalDrop = Math.Max(1, (int)Math.Round(calculatedDrop));

        return finalDrop;
    }


    /// <summary>
    /// Calculates experience reward when enemy was killed.
    /// Value depends on enemy's aggroRange, strength, dexterity and health.
    /// </summary>
    /// <returns>Experience value for killing enemy.</returns>
    protected int CalculateXPReward()
    {
        const int baseReward = 1;

        double aggroFactor = AggroRange * 0.2;
        double strengthFactor = Strength * 0.05;
        double agilityFactor = Dexterity * 0.1;
        double healthFactor = MaxHP * 0.1;

        double calculatedDrop = baseReward
            + aggroFactor
            + strengthFactor
            + healthFactor
            + agilityFactor;


        ///// Random factor +-20%
        double randomFactor = 0.8 + Randomizer.NextDouble() * 0.4;
        calculatedDrop *= randomFactor;

        int finalDrop = Math.Max(1, (int)calculatedDrop);

        return finalDrop;
    }
}