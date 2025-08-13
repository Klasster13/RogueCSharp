using Rogue.Common.Enums;

namespace Rogue.Domain.Services.UpdateService;

public interface IUpdateService : IObservable<UpdateType>
{
    public void Update(UpdateType value);
    public void Complete();
    public void Error(Exception error);
}
