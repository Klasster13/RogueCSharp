using Rogue.Domain.Entities;
using Rogue.Domain.Options;

namespace Rogue.Domain.Services.BalanceService.Impl;

public class BalanceService() : IBalanceService
{

    public float GetBalance(PlayerStatistics stats)
    {
        // -----------------------------------------
        // Hero stats factors
        // -----------------------------------------

        // Every level increase difficulty
        // Increase difficulty
        var playerLevelFactor = stats.PlayerLevel * BalanceOptions.PlayerLevelFactor;

        // Difference between start str and gained
        // Increase difficulty
        var strengthFactor = (stats.Strength - PlayerOptions.StartStr) * BalanceOptions.StrengthGainedFactor;

        // Difference between start dex and gained
        // Increase difficulty
        var dexterityFactor = (stats.Dexterity - PlayerOptions.StartDex) * BalanceOptions.DexterityGainedFactor;

        // Difference between start max health and gained
        // Increase difficulty
        // Decrease difficulty if maxHP is lower then start value
        // (ex. after fight with vampire)
        var maxHealthFactor = (stats.MaxHealth - PlayerOptions.StartMaxHP) * BalanceOptions.MaxHealthGainedFactor;

        // Missing health decrease difficulty
        // Decrease difficulty
        var missingHealthFactor = stats.MissingHealth * BalanceOptions.MissingHealthFactor;


        // -----------------------------------------
        // Level's factors
        // -----------------------------------------

        // Number of cleared levels
        // Increase difficulty
        var levelClearedFactor = stats.LevelsCleared * BalanceOptions.LevelClearedFactor;

        // Number of killed enemies
        // Increase difficulty
        var enemiesKilledFactor = stats.EnemiesKilled * BalanceOptions.EnemiesKilledFactor;

        // Difference between hits dealt and taken.
        // Increase difficulty with agressive gameplay
        var hitsFactor = (stats.HitsDealt - stats.HitsTaken) * BalanceOptions.HitsDifferenceFactor;


        // -----------------------------------------
        // Item's factors
        // -----------------------------------------

        // Number of found treasures
        // Increase difficulty
        var goldFactor = stats.Gold * BalanceOptions.GoldFactor;

        // Number of eaten food
        // Decrease difficulty
        var foodEatenFactor = stats.FoodEaten * BalanceOptions.FoodEatenFactor;

        // Number of food left after completing level
        // Increase difficulty
        var foodInInventoryFactor = stats.FoodInInventory * BalanceOptions.FoodInInventoryFactor;

        // Number of used scrolls
        // Increase difficulty
        var scrollsUsedFactor = stats.ScrollsUsed * BalanceOptions.ScrollsUsedFactor;


        // Resulting difficulty
        var difficulty = BalanceOptions.BaseDifficulty
            + playerLevelFactor
            + strengthFactor
            + dexterityFactor
            + maxHealthFactor
            + missingHealthFactor
            + levelClearedFactor
            + enemiesKilledFactor
            + hitsFactor
            + goldFactor
            + foodEatenFactor
            + foodInInventoryFactor
            + scrollsUsedFactor;

        // Resulting difficulty should be between min and max value
        return Math.Clamp(difficulty, BalanceOptions.MinDifficulty, BalanceOptions.MaxDifficulty);
    }
}
