using Mindmagma.Curses;
using Rogue.Common.Enums;
using Rogue.Common.Handlers;
using Rogue.Controller;
using Rogue.Domain.Options;
using Rogue.Presentation.Handlers;
using Rogue.Presentation.Options;

namespace Rogue.Presentation.ViewStates.Impl;

public class ViewStatistic(IView view, IController ctrl) : IViewState
{
    private readonly IView _view = view;
    private readonly IController _ctrl = ctrl;


    public bool Handle()
    {
        var stats = _ctrl.GetHistoryForPrint();
        int linesOnPage = 25;
        int turns = stats.Length / linesOnPage;
        int currentPage = 0;
        int startNumber = 1;
        string title = ViewOptions.StatisticTitle;
        string anyButton = ViewOptions.AnyButtonMessage;

        while (true)
        {
            NcursesHandlers.PrintInfo(title, anyButton);

            if (stats is null || stats.Length == 0)
            {
                PrintEmptyStats();
                NCurses.GetChar();
                _view.SetState(MenuState.Menu);
                return true;
            }

            var currentStats = stats.Skip(currentPage * linesOnPage).Take(linesOnPage).ToArray();
            var currentPageStartNumber = startNumber + currentPage * linesOnPage;
            NcursesHandlers.PrintStats(currentStats, currentPageStartNumber);

            PrintArrows(currentPage, turns);
            var input = UserInputHandler.GetUserAction(NCurses.GetChar());

            switch (input)
            {
                case UserAction.Left:
                    currentPage = Math.Max(0, currentPage - 1);
                    break;
                case UserAction.Right:
                    currentPage = Math.Min(turns, currentPage + 1);
                    break;
                default:
                    _view.SetState(MenuState.Menu);
                    return true;
            }
        }
    }


    private static void PrintEmptyStats()
    {
        string[] emptyStatsMessage =
            [
                "Hey, stranger!",
                "Looks like there's nothing yet.",
                "Go and play some games!",
                "^_^"
            ];


        var startY = LevelOptions.Height / 2 - emptyStatsMessage.Length / 2;
        foreach (var message in emptyStatsMessage)
        {
            var startX = NcursesHandlers.GetCenteredX(message);
            NCurses.MoveAddString(startY, startX, message);
            startY++;
        }
    }


    private static void PrintArrows(int currentPage, int turns)
    {
        const string leftMessage = "<= BACK";
        const string rightMessage = "NEXT =>";
        int startY = LevelOptions.Height - 2;
        int startXLeft = 2;
        int startXRight = LevelOptions.Width - startXLeft - rightMessage.Length;


        if (currentPage > 0)
            NCurses.MoveAddString(startY, startXLeft, leftMessage);

        if (currentPage < turns)
            NCurses.MoveAddString(startY, startXRight, rightMessage);
    }
}
