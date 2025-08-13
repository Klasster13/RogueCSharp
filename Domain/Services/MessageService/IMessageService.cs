namespace Rogue.Domain.Services.MessageService;

public interface IMessageService
{
    public void UpdateMessage(string message, bool isNextNeeded);
    public (string Message, bool IsNeedPressNext) GetMessage();
    public void DeleteMessage();
}
