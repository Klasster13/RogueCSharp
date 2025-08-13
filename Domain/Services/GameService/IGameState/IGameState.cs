using Rogue.Common.Enums;

namespace Rogue.Domain.Services.GameService.IGameState;

public interface IGameState
{
    public bool Handle(UserAction action);
}
