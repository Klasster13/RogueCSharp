using Rogue.Domain.Entities;
using Rogue.Domain.Options.Enums;

namespace Rogue.DataLayer.Models;

public class EnemyData
{
    public required EnemyType Type { get; set; }
    public required Point Position { get; set; }
    public int CurrentHP { get; set; }
    public int MaxHealth { get; set; }
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public virtual int Speed { get; set; }
    public virtual int AggroRange { get; set; }
    public virtual bool IsSleeping { get; set; } = false;
    public virtual bool GuaranteedDodge { get; set; } = false;
    public virtual bool GuaranteedAttack { get; set; } = false;
    public bool IsMimicRevealed { get; set; } = false;
    public bool IsGlostInvisible { get; set; } = false;
    public int GhostInvisibleTime { get; set; } = 0;
}