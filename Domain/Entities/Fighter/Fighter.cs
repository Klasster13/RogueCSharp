using Rogue.Common.Enums;

namespace Rogue.Domain.Entities.Fighter;

public abstract class Fighter(Point pos, MapSymbol symbol) : Entity(pos, symbol)
{
    public virtual int MaxHP { get; set; }
    public virtual int Health { get; set; }
    public virtual int Strength { get; set; }
    public virtual int Dexterity { get; set; }
    public virtual int Speed { get; set; }
    public virtual bool IsAlive { get; set; } = true;
    public virtual bool CanDamageMaxHealth { get; set; } = false;
    public virtual bool IsSleeping { get; set; } = false;
    public virtual bool GuaranteedDodge { get; set; } = false;
    public virtual bool GuaranteedAttack { get; set; } = false;
    public virtual bool CanCastSleep { get; set; } = false;
    public virtual int SleepCastChance { get; private set; } = 30;

    public virtual void TakeDamage(int healthDamage, int maxHealthDamage = 0)
    {
        Health = Math.Max(0, Health - healthDamage);

        if (Health <= 0)
        {
            IsAlive = false;
        }
    }
}
