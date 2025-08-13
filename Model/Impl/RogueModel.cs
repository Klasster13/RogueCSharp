using Rogue.DataLayer.SaveLoadHistoryService;
using Rogue.DataLayer.SaveLoadService;
using Rogue.Domain.Services.GameService;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.StatisticService;
using Rogue.Domain.Services.UpdateService;
using Rogue.Model;

namespace Rogue.Model.Impl;

public class RogueModel(
    IUpdateService updateService,
    IMessageService messageService,
    IStatisticService statisticService,
    IMapService mapService,
    ILevelService levelService,
    IPlayerService playerService,
    IGameService gameService,
    ISaveLoadService saveLoadService,
    ISaveLoadHistoryService saveLoadHistoryService
    ) : IModel
{
    public IUpdateService UpdateService { get; } = updateService;
    public IMessageService MessageService { get; } = messageService;
    public IStatisticService StatisticService { get; } = statisticService;
    public IMapService MapService { get; } = mapService;
    public ILevelService LevelService { get; } = levelService;
    public IPlayerService PlayerService { get; } = playerService;
    public IGameService GameService { get; } = gameService;
    public ISaveLoadService SaveLoadService { get; } = saveLoadService;
    public ISaveLoadHistoryService SaveLoadHistoryService { get; } = saveLoadHistoryService;
}
