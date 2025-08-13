using Rogue.Common.Enums;
using Rogue.Domain.Entities.Map;

namespace Rogue.Controller
{
    public interface IController
    {
        public bool StartGame(string playerName, bool WasGameLoaded = false);
        public void Subscribe(IObserver<UpdateType> observer);
        public List<List<MapObject>> GetMap();
        public (string Message, bool IsNeedPressNext) GetMessage();
        public bool UserInput(UserAction input);
        public string[] GetInventory();
        public int GetGold();
        public (int Health, int MaxHP) GetHealth();
        public (int BaseStr, int StrWithWeapon) GetStrength();
        public (int Lvl, int Exp) GetExperience();
        public int GetLevelNumber();
        public string[] GetCurrentStatistic();
        public bool LoadGame();
        public bool IsSaveExist();
        public (string Statistic, bool WinnerState)[] GetHistoryForPrint();
        public int GetPlayerPlacement();
    }
}