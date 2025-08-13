using Mindmagma.Curses;
using Rogue.Common.Enums;
using Rogue.Common.Handlers;
using Rogue.Controller;
using Rogue.Domain.Options;
using Rogue.Presentation.Handlers;
using Rogue.Presentation.Options;

namespace Rogue.Presentation.ViewStates.Impl;

public class ViewMenu(IView rogueView, IController controller) : IViewState
{
    private readonly IView _view = rogueView;
    private readonly IController _ctrl = controller;
    private MenuState menuState = MenuState.Game;
    private const int _startY = 2;

    private readonly string[] title =
            [
            "       ___             _____             ___              ___              ___       ",
            "      /\\  \\           /##\\  \\           /\\  \\            /\\__\\            /\\  \\      ",
            "     /##\\  \\         /####\\  \\         /##\\  \\          /##/  \\          /##\\  \\     ",
            "    /####\\  \\       /##__##\\  \\       /####\\  \\        /##/  /          /####\\  \\    ",
            "   /##/\\##\\  \\     /##/  \\##\\  \\     /##/\\##\\  \\      /##/  /          /##/\\##\\  \\   ",
            "  /##/__\\##\\  \\   /##/  / \\##\\  \\   /##/  \\##\\  \\    /##/  /   ___    /##/__\\##\\  \\  ",
            " /####\\  \\##\\  \\ /##/__/   \\##\\__\\ /##/  / \\##\\  \\  /##/  /   /\\  \\  /###\\  \\\\##\\  \\ ",
            "/##/\\##\\  \\##\\__\\|##|__|   |##|__|/##/__/   \\##\\__\\/##/__/   /##\\__\\/##/\\#\\  \\\\##\\__\\",
            "\\##/ |##\\_/##|__|\\##\\  \\   /##/  /\\##\\  \\ __|##|__||##|__\\  /##/  / \\##\\ \\#\\  \\\\/__/ ",
            " \\/__|######/  /  \\##\\  \\_/##/  /  \\##\\  /#\\ \\/__/ \\##\\   \\/##/  /   \\##\\ \\#\\  \\     ",
            "     |##\\__/__/    \\##\\  /##/  /    \\##\\ \\##\\ \\     \\##\\  /##/  /     \\##\\ \\#\\__\\    ",
            "     |##|  |        \\##\\/##/  /      \\##\\/##/  /     \\##\\/##/  /       \\##\\ \\/__/    ",
            "     |##|  |         \\####/  /        \\####/  /       \\####/  /         \\##\\__\\      ",
            "     \\__|__|          \\__/__/          \\__/__/         \\__/__/           \\/__/       ",
            ];


    private readonly string title2 = "The Adventure Game";

    public bool Handle()
    {
        Dictionary<MenuState, string> menuItems = new()
        {
            { MenuState.Game, "PLAY" },
            { MenuState.Continue, "CONTINUE"},
            { MenuState.Statistics, "STATISTICS" },
            { MenuState.Exit, "EXIT" }
        };

        bool saveExists = _ctrl.IsSaveExist();

        if (!saveExists)
        {
            menuItems.Remove(MenuState.Continue);
        }

        MenuState[] menuList = [.. menuItems.Keys];
        menuState = menuList.Contains(menuState) ? menuState : MenuState.Game;
        UserAction input;

        int defaultPairNumber = NcursesHandlers.InitColorPair();
        NCurses.AttributeOn(NCurses.ColorPair(defaultPairNumber));

        NCurses.Clear();
        PrintTitleScreen(_startY, title);

        int menuStartY = _startY + title.Length + 4;
        PrintMenu(menuStartY, menuItems);
        HighlightMenu(menuStartY, menuList, menuItems);
        NCurses.Refresh();

        while (true)
        {
            input = UserInputHandler.GetUserAction(NCurses.GetChar());

            if (input == UserAction.Exit)
            {
                return false;
            }

            if (input == UserAction.Up || input == UserAction.Down)
            {
                int currentIndex = Array.IndexOf(menuList, menuState);
                int nextIndex;
                if (input == UserAction.Up)
                {
                    nextIndex = (currentIndex - 1 + menuList.Length) % menuList.Length;
                }
                else
                {
                    nextIndex = (currentIndex + 1) % menuList.Length;
                }
                HighlightMenu(menuStartY, menuList, menuItems, deleteHightlight: true);
                menuState = menuList[nextIndex];
                HighlightMenu(menuStartY, menuList, menuItems);
                NCurses.Refresh();
            }
            else if (input == UserAction.Start)
            {
                switch (menuState)
                {
                    case MenuState.Game:
                        HandleGameState();
                        return true;
                    case MenuState.Continue:
                        _view.IsLoadingPreviousGame = true;
                        _view.SetState(MenuState.Game);
                        return true;
                    case MenuState.Statistics:
                        _view.SetState(MenuState.Statistics);
                        return true;
                    case MenuState.Exit:
                        return false;
                }
            }
        }
    }


    private void HandleGameState()
    {
        const string message = "Enter Rogue's name (1 - 10 characters):";
        const string errorMessage = "Name must be 3-10 characters long!";
        const int minLength = 3;
        const int maxLength = 10;

        int startY = _startY + title.Length + 4;
        int startX = NcursesHandlers.GetCenteredX(message);

        _view.SetState(MenuState.Game);
        _view.IsLoadingPreviousGame = false;
        NCurses.Clear();
        PrintTitleScreen(_startY, title);

        NCurses.MoveAddString(startY, startX, message);
        _view.PlayerName = NcursesHandlers.GetString(startY + 1, startX, maxLength, minLength, errorMessage).Trim();
    }


    private void PrintTitleScreen(int startY, string[] title)
    {
        NcursesHandlers.DrawRect(0, 0, LevelOptions.Width - 1, LevelOptions.Height - 1);

        int startX;
        int pairNumber = NcursesHandlers.InitColorPair(MapColor.Cyan);

        NCurses.AttributeOn(NCurses.ColorPair(pairNumber));
        foreach (string text in title)
        {
            startX = NcursesHandlers.GetCenteredX(text);
            NCurses.MoveAddString(startY, startX, text);
            startY++;
        }

        startX = NcursesHandlers.GetCenteredX(title2);
        NCurses.MoveAddString(++startY, startX, title2);
        NCurses.AttributeOff(NCurses.ColorPair(pairNumber));
    }


    private static void PrintMenu(int startY, Dictionary<MenuState, string> menuItems)
    {
        int verticalSpace = 2;

        foreach (var (state, text) in menuItems)
        {
            int x = NcursesHandlers.GetCenteredX(text);
            NCurses.MoveAddString(startY, x, text);
            startY += verticalSpace;
        }
    }

    private void HighlightMenu(int menuStartY, MenuState[] menuList, Dictionary<MenuState, string> menuItems, bool deleteHightlight = false)
    {
        int index = Array.IndexOf(menuList, menuState);
        int y = menuStartY + 2 * index;
        int x = NcursesHandlers.GetCenteredX(menuItems[menuState]);
        int textLength = menuItems[menuState].Length;
        NcursesHandlers.HighlightMenu(y, x, textLength, deleteHightlight);
    }
}
