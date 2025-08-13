using Rogue.Common.Enums;
using Rogue.Common.Handlers;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Options;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Services.GameService.IGameState.Impl;

public class InventoryState(IGameService gameService, IUpdateService updateService, IMessageService messageService, IPlayerService playerService, ILevelService levelService, IMapService mapService) : IGameState
{
    private readonly IGameService _gameService = gameService;
    private readonly IUpdateService _updateService = updateService;
    private readonly IMessageService _messageService = messageService;
    private readonly IPlayerService _playerService = playerService;
    private readonly ILevelService _levelService = levelService;
    private readonly IMapService _mapService = mapService;

    public bool Handle(UserAction action)
    {

        _gameService.SetGameState(GameState.Move);
        _updateService.Update(UpdateType.UpdateMap);
        int index = UserInputHandler.GetNumberFromUserAction(action);
        if (index == -1)
        {
            _messageService.DeleteMessage();
        }
        else
        {
            _playerService.TryUseItem(index - 1);
            var item = _playerService.GetHero().PreviousWeapon;
            if (item is not null)
            {
                DropItem(item!);
            }
        }
        return true;
    }

    private void DropItem(Item item)
    {
        int radius = 1;
        List<Entities.Point> list = [];
        var heroPoint = _playerService.GetHeroPos();

        for (int i = 0; i < 4; i++)
        {
            list = GetFreePoints(radius);
            if (list.Count > 0)
            {
                list = list.OrderBy(_ => Randomizer.Next()).ToList();
                item!.Point = list[0];
                _levelService.AddItem(_levelService.GetCurrentLevel().Sequence[0], item);
                _mapService.SetMapSymbol(item.Point, item.Symbol);
                _updateService.Update(UpdateType.UpdateMap);
                _messageService.UpdateMessage(_playerService.GetHero().Name + StatusMessage.DropedItem + item.Name + ".", false);
                _playerService.GetHero().PreviousWeapon = null;
                break;
            }
            radius++;
        }

    }

    private List<Entities.Point> GetFreePoints(int radius)
    {
        var heroPoint = _playerService.GetHeroPos();
        List<Entities.Point> list = [];

        for (int y = heroPoint.Y - radius; y <= heroPoint.Y + radius; y++)
        {
            for (int x = heroPoint.X - radius; x <= heroPoint.X + radius; x++)
            {
                var newPoint = new Entities.Point(y, x);
                var symbol = _mapService.GetMapSymbol(newPoint);
                if (symbol == MapSymbol.RoomFloor || symbol == MapSymbol.Corridor)
                {
                    list.Add(newPoint);
                }
            }
        }
        return list;
    }
}
