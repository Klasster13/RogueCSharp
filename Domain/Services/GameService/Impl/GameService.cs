using Rogue.Domain.Options.Enums;
using Rogue.Common.Enums;
using Rogue.Domain.Options;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.StatisticService;
using Rogue.Domain.Services.GameService.IGameState.Impl;
using Rogue.DataLayer.SaveLoadService;
using Rogue.DataLayer.SaveLoadHistoryService;
using Rogue.DataLayer.Models;
using Rogue.DataLayer.Options;

namespace Rogue.Domain.Services.GameService.Impl;

public class GameService(
IPlayerService playerService,
ILevelService levelService,
IMapService mapService,
IUpdateService updateService,
IMessageService messageService,
IStatisticService statisticService,
ISaveLoadService saveLoadService,
ISaveLoadHistoryService saveLoadHistoryService)
        : IGameService
{

    private readonly IPlayerService _playerService = playerService;
    private readonly ILevelService _levelService = levelService;
    private readonly IMapService _mapService = mapService;
    private readonly IUpdateService _updateService = updateService;
    private readonly IMessageService _messageService = messageService;
    private readonly IStatisticService _statisticService = statisticService;
    private readonly ISaveLoadService _saveLoadService = saveLoadService;
    private readonly ISaveLoadHistoryService _saveLoadHistoryService = saveLoadHistoryService;
    private IGameState.IGameState? _gameState;


    public void SetGameState(GameState state)
    {
        try
        {
            _gameState = MainFactory.MainFactory.GetRequiredState(state);
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
        }
    }


    public bool UserInput(UserAction action)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(_gameState, "No current state to handle.");
        }
        catch (Exception ex)
        {
            _updateService.Error(ex);
            return false;
        }
        return _gameState.Handle(action);
    }


    public bool StartGame(bool WasGameLoaded = false)
    {
        SetGameState(GameState.Move);

        if (!WasGameLoaded)
        {
            _levelService.GenerateLevel();
            _mapService.InitMap();
            _updateService.Update(UpdateType.UpdateMap);
            _messageService.UpdateMessage($"{StatusMessage.WelcomeStart} {_statisticService.PlayerName}. {StatusMessage.WelcomeEnd}", false);
        }
        return true;
    }

    public void StopGame(bool IsSavingStatisticToHistory = false)
    {

        if (IsSavingStatisticToHistory)
        {
            StatisticsData currentStatistics = _statisticService.GetStatisticsDataForSave();
            _saveLoadHistoryService.SaveStatisticsToHistory(currentStatistics, SaveOptions.StatsHistoryFilePath);
            _saveLoadService.DeleteSave(SaveOptions.SaveFilePath);
        }
        else
        {
            _saveLoadService.SaveGame(SaveOptions.SaveFilePath);
        }
        _playerService.StopGame();
        _levelService.StopGame();
        _mapService.StopGame();
        _statisticService.StopGame();
    }
}
