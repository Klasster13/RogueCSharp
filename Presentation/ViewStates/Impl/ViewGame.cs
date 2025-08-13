using Mindmagma.Curses;
using Rogue.Common.Enums;
using Rogue.Common.Handlers;
using Rogue.Controller;
using Rogue.Domain.Options;
using Rogue.Presentation.Handlers;
using Rogue.Presentation.Options;
using System.Text.RegularExpressions;
using System.Text;
using System.Xml.Linq;

namespace Rogue.Presentation.ViewStates.Impl;

public class ViewGame : IViewState, IObserver<UpdateType>
{
    private readonly IController _ctrl;
    private readonly IView _view;
    private readonly Dictionary<UpdateType, Action> _eventHandler;
    private bool _isGameAlive = false;


    public ViewGame(IController ctrl, IView rogueView)
    {
        _ctrl = ctrl;
        _view = rogueView;
        _eventHandler = CreateEventHandler();
        _ctrl.Subscribe(this);
    }

    private Dictionary<UpdateType, Action> CreateEventHandler()
    {
        return new()
        {
            { UpdateType.UpdateMessage,         UpdateMessage },
            { UpdateType.UpdateMap,             UpdateMap },
            { UpdateType.UpdateHP,              UpdateHP },
            { UpdateType.UpdateStr,             UpdateStrength },
            { UpdateType.UpdateLevelNumber,     UpdateLevelNumber },
            { UpdateType.UpdateGold,            UpdateGold },
            { UpdateType.UpdateExp,             UpdateExp },
            { UpdateType.UpdateInventory,       UpdateInventory },
            { UpdateType.UpdateCurrentStats,    CurrentStatsHandler },
            { UpdateType.Exit,                  HandleExit },
            { UpdateType.GameOver,              HandleGameOver }
        };
    }


    public bool Handle()
    {
        if (!_isGameAlive)
        {
            if (!_view.IsLoadingPreviousGame)
            {
                _isGameAlive = _ctrl.StartGame(_view.PlayerName, false);
                if (!_isGameAlive)
                {
                    throw new InvalidOperationException("Can't initialize game.");
                }
            }
            else
            {
                if (!LoadGame()) return true;
                _isGameAlive = _ctrl.StartGame(_view.PlayerName, true);
            }
        }

        UpdateStats();
        UpdateMap(); // Ensure map is drawn initially
        UpdateMessage(); // Ensure initial message is shown

        while (_isGameAlive)
        {
            var input = UserInputHandler.GetUserAction(NCurses.GetChar());
            if (!_ctrl.UserInput(input)) break;
        }
        return true;
    }


    private bool LoadGame()
    {
        if (_ctrl.LoadGame())
        {
            return true;
        }
        _view.IsLoadingPreviousGame = false;
        _view.SetState(MenuState.Menu);
        return false;
    }


    public void OnNext(UpdateType type)
    {
        if (_eventHandler.TryGetValue(type, out Action? value))
        {
            value();
        }
    }


    private void UpdateMessage()
    {
        (string message, bool isNeedPressNext) = _ctrl.GetMessage();
        NCurses.Move(0, 0);
        NCurses.ClearToEndOfLine();
        NCurses.AddString(message);

        if (isNeedPressNext)
        {
            int pairNumber = NcursesHandlers.InitColorPair(MapColor.Black, MapColor.White);
            NCurses.AddChar(' ');
            NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
            NCurses.AddString("MORE");
            NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
            UserInputHandler.WaitUntilUserAction(UserAction.Next);
        }
    }

    private void UpdateMap()
    {
        var map = _ctrl.GetMap();
        for (int y = 0; y < LevelOptions.Height; y++)
        {
            for (int x = 0; x < LevelOptions.Width; x++)
            {
                var cell = map[y][x];
                int pairNumber;
                char displayChar;

                pairNumber = NcursesHandlers.InitColorPair(cell.FontColor, cell.BackgroundColor);
                displayChar = (char)cell.MapSymbol;

                NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
                NCurses.MoveAddChar(y + ViewOptions.MessageHeight, x, displayChar);
                NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
            }
        }
    }

    private static void ClearMap()
    {
        for (int y = 0; y < LevelOptions.Height; y++)
        {
            NCurses.Move(y + ViewOptions.MessageHeight, 0);
            NCurses.ClearToEndOfLine();
        }
    }

    private void UpdateStats()
    {
        UpdateLevelNumber();
        UpdateHP();
        UpdateStrength();
        UpdateGold();
        UpdateExp();
    }

    private void UpdateLevelNumber()
    {
        int number = _ctrl.GetLevelNumber();
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 0);
        NCurses.AddString($"Level:{number}");
    }

    private void UpdateHP()
    {
        (int HP, int maxHP) = _ctrl.GetHealth();
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 10);
        NCurses.AddString($"HP:{HP}({maxHP}) ");
    }

    private void UpdateStrength()
    {
        (int str, int strMax) = _ctrl.GetStrength();
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 22);
        NCurses.AddString($"Str:{str}({strMax}) ");
    }

    private void UpdateGold()
    {
        int gold = _ctrl.GetGold();
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 33);
        NCurses.AddString($"Gold:{gold} ");
    }

    private void UpdateExp()
    {
        (int lvl, int exp) = _ctrl.GetExperience();
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 42);
        NCurses.AddString($"Exp:{lvl}/{exp} ");
    }

    private static void ClearStats()
    {
        NCurses.Move(ViewOptions.MessageHeight + LevelOptions.Height, 0);
        NCurses.ClearToEndOfLine();
    }

    private void UpdateInventory()
    {
        var list = _ctrl.GetInventory();
        ClearMap();
        int startY = 0;
        int startX = 1;
        foreach (var item in list)
        {
            NCurses.MoveAddString(startY + ViewOptions.MessageHeight, startX, $"{startY + 1}) {item}");
            startY += 1;
        }
    }

    private void CurrentStatsHandler()
    {
        _view.SetState(MenuState.CurrentStats);
    }


    private void HandleExit()
    {
        _isGameAlive = false;
        _view.SetState(MenuState.Menu);
    }


    private void HandleGameOver()
    {
        var (title, _) = _ctrl.GetMessage();
        _isGameAlive = false;
        const string anyButton = "PRESS NEXT BUTTON";
        string line = new('-', 30);
        int startNumber = 1;
        int startY = 2;
        int startX = 2;
        int showCount = 10;

        var placement = _ctrl.GetPlayerPlacement();
        var statistic = _ctrl.GetHistoryForPrint();
        var topStats = statistic.Take(showCount).ToArray();

        string[] congrats =
            [
                "CONGRATULATION!",
                $"You won and took {placement + startNumber} place!"
            ];

        string[] regrets =
            [
                "Sadly, but you died!",
                $"Good luck next time, rogue!"
            ];

        NcursesHandlers.PrintInfo(title, anyButton);
        NcursesHandlers.PrintStats(topStats, startNumber);

        startY += topStats.Length + 1;
        if (placement > 10)
        {
            for (int i = 0; i < 2; i++)
            {
                NCurses.MoveAddString(startY, startX, "...");
                startY++;
            }
            int winnerColor = NcursesHandlers.InitColorPair(MapColor.Green, MapColor.Black);
            int looserColor = NcursesHandlers.InitColorPair(MapColor.Red, MapColor.Black);
            int pairNumber = statistic[placement].WinnerState ? winnerColor : looserColor;
            NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
            NCurses.MoveAddString(startY, startX, $"{placement + startNumber,-3}");
            NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
            NCurses.AddString(statistic[placement].Statistic);
            startY += 2;
        }

        NCurses.MoveAddString(startY, NcursesHandlers.GetCenteredX(line), line);
        startY += 2;

        var finalMessage = statistic[placement].WinnerState ? congrats : regrets;
        foreach (var item in finalMessage)
        {
            startX = NcursesHandlers.GetCenteredX(item);
            NCurses.MoveAddString(startY, startX, item);
            startY++;
        }

        UserInputHandler.WaitUntilUserAction(UserAction.Next);
        _view.SetState(MenuState.Menu);
    }


    public void OnCompleted()
    {
        throw new NotImplementedException();
    }


    public void OnError(Exception error)
    {
        const string title = "ERROR";
        const string nextButtonMessage = "PRESS NEXT BUTTON";
        const string message = "Some exception occurred:";
        const string newGameMessage = "Please start new game.";
        var exceptionMessage = error.Message;
        int startY = LevelOptions.Height / 2 - 2;
        int maxWidth = LevelOptions.Width - 3;

        NcursesHandlers.PrintInfo(title, nextButtonMessage);

        int startX = NcursesHandlers.GetCenteredX(message);
        NCurses.MoveAddString(startY, startX, message);
        startY++;

        if (exceptionMessage is not null && exceptionMessage.Length > 0)
        {
            var lines = SplitString(exceptionMessage, maxWidth);
            if (lines.Count > 0)
            {
                startX = NcursesHandlers.GetCenteredX(lines[0]);
                foreach (var line in lines)
                {
                    NCurses.MoveAddString(startY, startX, line);
                    startY++;
                }
            }
        }
        startY++;

        startX = NcursesHandlers.GetCenteredX(newGameMessage);
        NCurses.MoveAddString(startY, startX, newGameMessage);

        NCurses.Refresh();
        UserInputHandler.WaitUntilUserAction(UserAction.Next);
        _view.SetState(MenuState.Menu);
    }


    private static List<string> SplitString(string text, int maxLineLength)
    {
        List<string> lines = [];
        string pattern = @"(\S+\s*)";
        var matches = Regex.Matches(text, pattern);
        StringBuilder currentLine = new();

        foreach (Match match in matches)
        {
            var word = match.Value;
            if (currentLine.Length + word.Length <= maxLineLength)
                currentLine.Append(word);
            else
            {
                lines.Add(currentLine.ToString().Trim());
                currentLine.Clear();
                currentLine.Append(word);
            }
        }

        if (currentLine.Length > 0)
            lines.Add(currentLine.ToString().Trim());

        return lines;
    }

}
