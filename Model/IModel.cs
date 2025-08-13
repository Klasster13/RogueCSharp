using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Services.GameService;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.StatisticService;
using Rogue.DataLayer.SaveLoadService;
using Rogue.DataLayer.SaveLoadHistoryService;
namespace Rogue.Model;

public interface IModel
{
    public IUpdateService UpdateService { get; }
    public IMessageService MessageService { get; }
    public IStatisticService StatisticService { get; }
    public IMapService MapService { get; }
    public ILevelService LevelService { get; }
    public IPlayerService PlayerService { get; }
    public IGameService GameService { get; }
    public ISaveLoadService SaveLoadService { get; }
    public ISaveLoadHistoryService SaveLoadHistoryService { get; }
}
