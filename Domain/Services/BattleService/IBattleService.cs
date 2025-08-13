using Rogue.Domain.Entities.Fighter;

namespace Rogue.Domain.Services.BattleService
{
    public interface IBattleService
    {
        public bool TryAttack(Fighter attacker, Fighter target);
    }
}
