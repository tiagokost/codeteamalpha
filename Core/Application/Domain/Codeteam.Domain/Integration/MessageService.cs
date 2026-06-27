namespace Codeteam.Domain.Integration;

public interface IMessageService
{
    void SendMail(string mailSender, string mailRecipient, string title, string htmlMsg);
}