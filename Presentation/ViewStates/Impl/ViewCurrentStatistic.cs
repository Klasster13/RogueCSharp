using Mindmagma.Curses;
using Rogue.Controller;
using Rogue.Presentation.Handlers;
using Rogue.Presentation.Options;

namespace Rogue.Presentation.ViewStates.Impl
{
    public class ViewCurrentStatistic(IView view, IController ctrl) : IViewState
    {
        private readonly IView _view = view;
        private readonly IController _ctrl = ctrl;

        public bool Handle()
        {
            string title = ViewOptions.StatisticTitle;
            string anyButton = ViewOptions.AnyButtonMessage;

            NcursesHandlers.PrintInfo(title, anyButton);
            PrintStats();

            NCurses.GetChar();

            _view.SetState(MenuState.Game);

            return true;
        }

        private void PrintStats()
        {
            var stats = _ctrl.GetCurrentStatistic();
            int startX = 2;
            int startY = 2;

            foreach (var line in stats)
            {
                NCurses.MoveAddString(startY++, startX, line);
            }
        }
    }
}
