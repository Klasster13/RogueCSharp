using Rogue.Common.Enums;
using Rogue.Domain.Options.Enums;

namespace Rogue.Domain.Services.GameService;

public interface IGameService
{
    public bool StartGame(bool WasGameLoaded = false);
    public void StopGame(bool IsSavingStatisticToHistory = false);
    public bool UserInput(UserAction action);

    /// <summary>
    /// Sets the current game state.
    /// </summary>
    /// <param name="gameState">The game state to set.</param>
    public void SetGameState(GameState value);

}
