using Rogue.Domain.Entities;

namespace Rogue.Domain.Services.BalanceService;

public interface IBalanceService
{
    public float GetBalance(PlayerStatistics playerStatistic);
}
