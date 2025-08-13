using Rogue.Common.Enums;
using Rogue.Domain.Services.UpdateService;

namespace Rogue.Domain.Services.UpdateService.Impl;

public class UpdateService() : IUpdateService
{
    private readonly List<IObserver<UpdateType>> _observers = [];

    public IDisposable Subscribe(IObserver<UpdateType> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public void Update(UpdateType value)
    {
        foreach (var observer in _observers)
        {
            observer.OnNext(value);
        }
    }


    private class Unsubscriber(List<IObserver<UpdateType>> observers, IObserver<UpdateType> observer) : IDisposable
    {
        private List<IObserver<UpdateType>> _observers = observers;
        private IObserver<UpdateType> _observer = observer;

        public void Dispose()
        {
            if (_observers != null && _observers.Contains(_observer))
            {
                _observers.Remove(_observer);
            }
        }
    }


    public void Complete()
    {
        foreach (var observer in _observers)
        {
            observer.OnCompleted();
        }
        _observers.Clear();
    }

    public void Error(Exception error)
    {
        foreach (var observer in _observers)
        {
            observer.OnError(error);
        }
    }
}
