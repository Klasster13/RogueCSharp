using Rogue.Common.Enums;
using Rogue.DataLayer.Options;
using Rogue.Domain.Entities.Map;
using Rogue.Model;

namespace Rogue.Controller.Impl
{
    public class RogueController(IModel model) : IController
    {
        private readonly IModel _model = model;

        public bool UserInput(UserAction action) => _model.GameService.UserInput(action);
        public bool StartGame(string playerName, bool WasGameLoaded = false)
        {
            if (!WasGameLoaded)
            {
                _model.StatisticService.PlayerName = playerName;
            }
            return _model.GameService.StartGame(WasGameLoaded);
        }
        public void Subscribe(IObserver<UpdateType> observer) => _model.UpdateService.Subscribe(observer);
        public List<List<MapObject>> GetMap() => _model.MapService.GetMap();
        public (string, bool) GetMessage() => _model.MessageService.GetMessage();
        public string[] GetInventory() => _model.PlayerService.GetInventory();
        public int GetGold() => _model.PlayerService.GetGold();
        public (int, int) GetHealth() => _model.PlayerService.GetHealth();
        public (int, int) GetStrength() => _model.PlayerService.GetStrength();
        public int GetLevelNumber() => _model.LevelService.GetLevelNumber();
        public (int, int) GetExperience() => _model.PlayerService.GetExperience();
        public string[] GetCurrentStatistic() => _model.StatisticService.GetStatisticForPrint();
        public bool LoadGame() => _model.SaveLoadService.LoadGame(SaveOptions.SaveFilePath);
        public bool IsSaveExist() => _model.SaveLoadService.IsSaveExist(SaveOptions.SaveFilePath);
        public (string, bool)[] GetHistoryForPrint() => _model.SaveLoadHistoryService.GetHistoryForPrint();
        public int GetPlayerPlacement() => _model.SaveLoadHistoryService.PlayerPlacement;
    }
}
