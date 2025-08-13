using Rogue.Presentation.Options;

namespace Rogue.Presentation;

public interface IView
{
    public string PlayerName { get; set; }
    public bool IsLoadingPreviousGame { get; set; }
    public void InitGame();
    public void SetState(MenuState state);
}
