namespace Rogue.Domain.Options;

public class BalanceOptions
{
    public const float BaseDifficulty = 1.0f;
    public const float MinDifficulty = 0.7f;
    public const float MaxDifficulty = 1.5f;

    public const float PlayerLevelFactor = 0.005f;
    public const float StrengthGainedFactor = 0.002f;
    public const float DexterityGainedFactor = 0.002f;
    public const float MaxHealthGainedFactor = 0.002f;
    public const float MissingHealthFactor = -0.01f;

    public const float LevelClearedFactor = 0.01f;
    public const float EnemiesKilledFactor = 0.001f;
    public const float HitsDifferenceFactor = 0.01f;

    public const float GoldFactor = 0.001f;
    public const float FoodEatenFactor = -0.01f;
    public const float FoodInInventoryFactor = 0.01f;
    public const float ScrollsUsedFactor = 0.003f;
}
