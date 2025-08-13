using Rogue.Domain.Entities;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Options;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.StatisticService;

namespace Rogue.Domain.Services.BattleService.Impl
{
    public class BattleService(IMessageService messageService, IStatisticService statisticService) : IBattleService
    {
        private readonly IMessageService _messageService = messageService;
        private readonly IStatisticService _statisticService = statisticService;

        public bool TryAttack(Fighter attacker, Fighter target)
        {
            if (attacker.IsSleeping) return false;

            bool state = attacker is Hero;

            if (target.GuaranteedDodge == true && attacker.GuaranteedAttack == false)
            {
                _messageService.UpdateMessage($"{attacker.Name} missed on {target.Name.ToLower()}.", state);
                target.GuaranteedDodge = false;
                return false;
            }

            double attackerDex = attacker.Dexterity;
            double targetDex = target.Dexterity;

            double randomFactor = Randomizer.NextDouble() * 10 - 5;
            double hitChance = Math.Max(5, Math.Min(95, (attackerDex / (attackerDex + targetDex)) * 100 + randomFactor));

            if (hitChance >= Randomizer.Next(100) || attacker.GuaranteedAttack)
            {
                attacker.GuaranteedAttack = false;
                int HPdamage = (attacker is Hero hero) ? hero.StrengthWithWeapon : attacker.Strength;
                int maxHPdamage = 0;

                if (attacker.CanDamageMaxHealth)
                {
                    maxHPdamage = HPdamage / 5;
                    _messageService.UpdateMessage($"{attacker.Name} attacked {target.Name.ToLower()} for {HPdamage}. {target.Name} lost {maxHPdamage} max health.", state);
                }
                else
                {
                    _messageService.UpdateMessage($"{attacker.Name} attacked {target.Name.ToLower()} for {HPdamage}.", state);
                }
                target.TakeDamage(HPdamage, maxHPdamage);

                if (attacker.CanCastSleep && Randomizer.Next(100) < attacker.SleepCastChance)
                {
                    _messageService.UpdateMessage($"{attacker.Name} {StatusMessage.CastSleepOn} {target.Name.ToLower()}.", state);
                    target.IsSleeping = true;
                }
                if (attacker is Hero)
                {
                    _statisticService.IncreaseHitsDealt();
                    if (target.IsAlive == false)
                    {
                        _statisticService.IncreaseEnemiesKilled();
                    }
                }
                else if (target is Hero)
                {
                    _statisticService.IncreaseHitsTaken();
                }
                return true;
            }
            _messageService.UpdateMessage($"{attacker.Name} missed on {target.Name.ToLower()}.", state);

            return false;
        }
    }
}
