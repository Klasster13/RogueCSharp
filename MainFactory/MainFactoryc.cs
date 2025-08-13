using Rogue.Controller;
using Rogue.Controller.Impl;
using Rogue.Domain.Services.BattleService;
using Rogue.Domain.Services.BattleService.Impl;
using Rogue.Domain.Services.GameService;
using Rogue.Domain.Services.GameService.Impl;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.LevelService.Impl;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MapService.Impl;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.MessageService.Impl;
using Rogue.Domain.Services.MovementService;
using Rogue.Domain.Services.MovementService.Impl;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.PlayerService.Impl;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Services.UpdateService.Impl;
using Rogue.Presentation;
using Rogue.Presentation.Impl;
using Microsoft.Extensions.DependencyInjection;
using Rogue.Domain.Services.GameService.IGameState;
using Rogue.Domain.Services.GameService.IGameState.Impl;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Services.StatisticService;
using Rogue.Domain.Services.StatisticService.Impl;
using Rogue.Presentation.ViewStates;
using Rogue.Presentation.ViewStates.Impl;
using Rogue.Presentation.Options;
using Rogue.DataLayer.SaveLoadService;
using Rogue.DataLayer.SaveLoadHistoryService;
using Rogue.DataLayer.SaveLoadService.Impl;
using Rogue.DataLayer.SaveLoadHistoryService.Impl;
using Rogue.Model;
using Rogue.Model.Impl;
using Rogue.Domain.Services.BalanceService;
using Rogue.Domain.Services.BalanceService.Impl;

namespace Rogue.MainFactory;

public static class MainFactory
{
    private static readonly IServiceCollection services = new ServiceCollection()
            .AddSingleton<IUpdateService, UpdateService>()
            .AddSingleton<IMessageService, MessageService>()
            .AddSingleton<IPlayerService, PlayerService>()
            .AddSingleton<IBattleService, BattleService>()
            .AddSingleton<ILevelService, LevelService>()
            .AddSingleton<IMapService, MapService>()
            .AddSingleton<IMovementService, MovementService>()
            .AddSingleton<IGameService, GameService>()
            .AddSingleton<IStatisticService, StatisticService>()
            .AddSingleton<ISaveLoadService, SaveLoadService>()
            .AddSingleton<ISaveLoadHistoryService, SaveLoadHistoryService>()
            .AddSingleton<IBalanceService, BalanceService>()

            .AddSingleton<IModel, RogueModel>()
            .AddSingleton<IController, RogueController>()
            .AddSingleton<IView, RogueView>()
            .AddKeyedSingleton<IGameState, MoveState>(GameState.Move)
            .AddKeyedSingleton<IGameState, InventoryState>(GameState.Inventory)
            .AddKeyedSingleton<IViewState, ViewGame>(MenuState.Game)
            .AddKeyedSingleton<IViewState, ViewMenu>(MenuState.Menu)
            .AddKeyedSingleton<IViewState, ViewStatistic>(MenuState.Statistics)
            .AddKeyedSingleton<IViewState, ViewCurrentStatistic>(MenuState.CurrentStats);



    public static IGameState GetRequiredState(GameState state) => _serviceProvider.GetRequiredKeyedService<IGameState>(state);
    public static IViewState GetRequiredState(MenuState state) => _serviceProvider.GetRequiredKeyedService<IViewState>(state);


    private static readonly IServiceProvider _serviceProvider = services.BuildServiceProvider();

    public static IModel CreateRogueModel() => _serviceProvider.GetRequiredService<IModel>();
    public static IController CreateRogueController() => _serviceProvider.GetRequiredService<IController>();
    public static IView CreateRogueView() => _serviceProvider.GetRequiredService<IView>();
}