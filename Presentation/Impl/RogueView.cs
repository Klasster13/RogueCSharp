using Rogue.Presentation.Handlers;
using Rogue.Presentation.Options;
using Rogue.Presentation.ViewStates;

namespace Rogue.Presentation.Impl;

public class RogueView : IView
{
    private IViewState? _viewState;
    public string PlayerName { get; set; } = string.Empty;
    public bool IsLoadingPreviousGame { get; set; } = false;

    public void SetState(MenuState state)
    {
        _viewState = MainFactory.MainFactory.GetRequiredState(state);
    }

    public void InitGame()
    {
        NcursesHandlers.InitNcurses();
        SetState(MenuState.Menu);
        while (_viewState?.Handle() == true) { }
        NcursesHandlers.DisableNcurses();
    }
}
