using Rogue.Common.Enums;
using Rogue.Domain.Entities.Fighter.Enemy;
using Rogue.Domain.Entities.Item;
using Rogue.Domain.Entities;
using Rogue.Domain.Options.Enums;
using Rogue.Domain.Entities.Fighter;
using Rogue.Domain.Options;
using Rogue.Domain.Services.BattleService;
using Rogue.Domain.Services.LevelService;
using Rogue.Domain.Services.MapService;
using Rogue.Domain.Services.MessageService;
using Rogue.Domain.Services.PlayerService;
using Rogue.Domain.Services.UpdateService;
using Rogue.Domain.Services.StatisticService;
using Rogue.Domain.Services.MovementService;
using Rogue.Domain.Entities.Fighter.Hero;
using Rogue.Domain.Services.BalanceService;

namespace Rogue.Domain.Services.GameService.IGameState.Impl;

public class MoveState : IGameState
{
    private readonly IGameService _gameService;
    private readonly IPlayerService _playerService;
    private readonly ILevelService _levelService;
    private readonly IMapService _mapService;
    private readonly IUpdateService _updateService;
    private readonly IMessageService _messageService;
    private readonly IBattleService _battleService;
    private readonly IMovementService _movementService;
    private readonly IStatisticService _statisticService;
    private readonly IBalanceService _balanceService;
    private readonly Dictionary<UserAction, Func<bool>> _userActionHandlers;

    public MoveState(
        IGameService gameService,
        IPlayerService playerService,
        ILevelService levelService,
        IMapService mapService,
        IUpdateService updateService,
        IMessageService messageService,
        IBattleService battleService,
        IMovementService movementService,
        IStatisticService statisticService,
        IBalanceService balanceService)
    {
        _gameService = gameService;
        _playerService = playerService;
        _levelService = levelService;
        _mapService = mapService;
        _battleService = battleService;
        _updateService = updateService;
        _messageService = messageService;
        _movementService = movementService;
        _statisticService = statisticService;
        _balanceService = balanceService;
        _userActionHandlers = CreateUserActionHandlers();
    }

    private Dictionary<UserAction, Func<bool>> CreateUserActionHandlers()
    {
        return new()
        {
            { UserAction.Up,     () => Move(-1, 0) },
            { UserAction.Right,  () => Move(0, 1) },
            { UserAction.Down,   () => Move(1, 0) },
            { UserAction.Left,   () => Move(0, -1) },
            { UserAction.Food,   () => OpenInventory(ItemType.Food) },
            { UserAction.Potion, () => OpenInventory(ItemType.Potion) },
            { UserAction.Scroll, () => OpenInventory(ItemType.Scroll) },
            { UserAction.Weapon, () => OpenInventory(ItemType.Weapon) },
            { UserAction.Key,    () => OpenInventory(ItemType.Key) },
            { UserAction.Start,  () => TryUseExit() },
            { UserAction.Exit, () => ExitHandler() },
            { UserAction.CurrentStats, () => CurrentStatsHandler() }
        };
    }


    public bool Handle(UserAction action)
    {
        if (_userActionHandlers.TryGetValue(action, out var func))
        {
            return func();
        }
        return true;
    }



    private bool CheckIfPlayerAlive()
    {
        if (_playerService.IsAlive()) return true;

        return FinishGame(StatusMessage.YouDied);
    }


    private bool FinishGame(string message)
    {
        _gameService.StopGame(IsSavingStatisticToHistory: true);
        _messageService.UpdateMessage(message, isNextNeeded: false);
        _updateService.Update(UpdateType.GameOver);
        return false;
    }


    private bool Move(int dy, int dx)
    {
        _messageService.DeleteMessage();
        if (!MoveHero(dy, dx)) return false;
        return MoveEnemy();
    }


    private bool MoveHero(int dy, int dx)
    {
        _playerService.CheckBuff();
        if (_playerService.IsSleeping())
        {
            _playerService.SetSleep(false);
            return true;
        }

        Point oldPoint = _playerService.GetHeroPos();
        Point newPoint = oldPoint with { Y = oldPoint.Y + dy, X = oldPoint.X + dx };

        newPoint = _movementService.Move(_playerService.GetHero(), Point.Base, Point.Base, newPoint);

        if (oldPoint == newPoint) return true;

        var obj = _levelService.GetEntity(newPoint);

        switch (obj)
        {
            case Enemy enemy:
                AttackEnemy(enemy);
                break;
            case Door door:
                MoveOnDoor(door);
                break;
            case Item item:
                TakeItem(item);
                break;
            default:
                MoveIn(_playerService.GetHero(), newPoint);
                break;
        }
        // Update FOV after any successful move or interaction
        _mapService.UpdatePlayerFov();

        _updateService.Update(UpdateType.UpdateMap);
        return CheckIfPlayerAlive();
    }


    private void MoveIn(Fighter fighter, Point newPoint)
    {
        if (fighter is Hero) { _statisticService.IncreaseMoves(); }
        Point oldPoint = fighter.Point;
        fighter.Point = newPoint;
        _mapService.MoveMapSymbol(oldPoint, fighter.Point);
        _updateService.Update(UpdateType.UpdateMap);
    }


    private void MoveOnDoor(Door door)
    {
        if (door.IsOpened == false && _playerService.IsHasTheKey(door.Color))
        {
            door.IsOpened = true;
            _messageService.UpdateMessage($"{door.Name} {StatusMessage.HasBeenOpened}", false);
            _mapService.RemoveMapSymbol(door.Point);
        }

        if (door.IsOpened)
        {
            _statisticService.IncreaseMoves();
            MoveIn(_playerService.GetHero(), door.Point);
        }
        else
        {
            _messageService.UpdateMessage($"{StatusMessage.NeedToFind} {door.Color.ToString().ToLower()} {StatusMessage.Key}.", true);
        }
    }


    private bool TryUseExit()
    {
        var obj = _levelService.GetEntity(_playerService.GetHeroPos());

        if (obj is Exit)
        {

            if (_levelService.IsLastLevel())
            {
                _statisticService.SetWinner();
                return FinishGame(StatusMessage.YouWon);
            }
            _statisticService.IncreaseLevelsCleared();
            var difficultyFactor = _balanceService.GetBalance(GetPlayerStatistics());
            _statisticService.StartNewLevelStatistic();
            _playerService.RemoveKeysFromBackpack();
            _levelService.GenerateLevel(difficultyFactor);
            _mapService.InitMap();
            _updateService.Update(UpdateType.UpdateMap);
            _updateService.Update(UpdateType.UpdateLevelNumber);
        }
        return true;
    }


    private PlayerStatistics GetPlayerStatistics()
    {
        var stats = _statisticService.GetCurrentStatistic();
        var hero = _playerService.GetHero();

        return new()
        {
            PlayerLevel = stats.PlayerLevel,
            EnemiesKilled = stats.EnemiesKilled,
            HitsDealt = stats.HitsDealt,
            HitsTaken = stats.HitsTaken,
            LevelsCleared = stats.LevelCleared,
            Gold = stats.Gold,
            Strength = hero.Strength - (hero.Weapon?.Strength ?? 0),
            Dexterity = hero.Dexterity,
            MaxHealth = hero.MaxHP,
            FoodInInventory = 0,
            MissingHealth = hero.MaxHP - hero.Health,
            FoodEaten = stats.FoodEaten,
            ScrollsUsed = stats.ScrollsUsed
        };
    }


    private void AttackEnemy(Enemy enemy)
    {

        if (_battleService.TryAttack(_playerService.GetHero(), enemy) == false || enemy.IsAlive)
        {
            return;
        }
        _levelService.RemoveEnemy(enemy);
        _mapService.RemoveMapSymbol(enemy.Point);
        _updateService.Update(UpdateType.UpdateMap);
        _messageService.UpdateMessage($"{_playerService.GetHero().Name} {StatusMessage.Defeated} {enemy.Name}.", false);
        _playerService.AddGold(enemy.Bounty);
        _playerService.AddExp(enemy.XPreward);
        _updateService.Update(UpdateType.UpdateHP);
        _updateService.Update(UpdateType.UpdateExp);
        _updateService.Update(UpdateType.UpdateGold);
    }


    private void TakeItem(Item item)
    {
        if (_playerService.TryAddItem(item))
        {
            _levelService.RemoveItem(item);
        }
        _statisticService.IncreaseMoves();
        MoveIn(_playerService.GetHero(), item.Point);
    }


    private bool MoveEnemy()
    {
        Point heroPoint = _playerService.GetHeroPos();
        Fighter hero = _playerService.GetHero();
        foreach (var enemy in _levelService.GetCurrentLevel().Enemies.Cast<Fighter>())
        {
            if (enemy.IsSleeping)
            {
                enemy.IsSleeping = false;
                continue;
            }
            var room = _levelService.GetRoom(enemy.Point);
            var topLeft = room?.TopLeft ?? Point.Base;
            var botRight = room?.BotRight ?? Point.Base;
            var newPoint = _movementService.Move(enemy, topLeft, botRight, heroPoint);

            if (enemy.Point == newPoint) { continue; }

            if (newPoint == heroPoint)
            {
                if (_battleService.TryAttack(enemy, hero))
                {
                    if (CheckIfPlayerAlive() == false)
                    {
                        return false;
                    }
                    _updateService.Update(UpdateType.UpdateHP);
                    _updateService.Update(UpdateType.UpdateMap);
                }
            }
            else
            {
                MoveIn(enemy, newPoint);
            }
            _mapService.SetMapSymbol(enemy.Point, enemy.Symbol);
        }
        return true;
    }


    private bool OpenInventory(ItemType type)
    {
        string s = (type == ItemType.Food) ? string.Empty : "s";
        if (_playerService.IsThereAnyItems(type))
        {
            _gameService.SetGameState(GameState.Inventory);
            _messageService.UpdateMessage(type + s, false);
            _updateService.Update(UpdateType.UpdateInventory);
            return true;
        }
        _messageService.UpdateMessage($"{StatusMessage.EmptyInventory1} {type.ToString().ToLower()} {StatusMessage.EmptyInventory2}", false);
        _gameService.SetGameState(GameState.Move);
        return true;
    }


    private bool ExitHandler()
    {
        _gameService.StopGame(IsSavingStatisticToHistory: false);
        _updateService.Update(UpdateType.Exit);
        return false;
    }


    private bool CurrentStatsHandler()
    {
        _updateService.Update(UpdateType.UpdateCurrentStats);
        return false;
    }
}