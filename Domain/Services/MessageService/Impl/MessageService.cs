using Rogue.Common.Enums;
using Rogue.Domain.Services.UpdateService;

namespace Rogue.Domain.Services.MessageService.Impl;

public class MessageService(IUpdateService updateService) : IMessageService
{
    private readonly IUpdateService _updateService = updateService;
    private string _message = string.Empty;
    private bool _needPressNext = false;

    public void UpdateMessage(string message, bool isNextNeeded)
    {
        _message = message;
        _needPressNext = isNextNeeded;
        _updateService.Update(UpdateType.UpdateMessage);
        if (_needPressNext) DeleteMessage();
    }

    public (string, bool) GetMessage() => (_message, _needPressNext);

    public void DeleteMessage()
    {
        _message = string.Empty;
        _needPressNext = false;
        _updateService.Update(UpdateType.UpdateMessage);
    }
}
