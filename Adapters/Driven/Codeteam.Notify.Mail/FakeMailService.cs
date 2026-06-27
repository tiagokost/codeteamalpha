using System.Diagnostics;
using Codeteam.Domain.Integration;

namespace Codeteam.Notify.Mail;

public class FakeMailService : IMessageService
    
{
    public void SendMail(string mailSender, string mailRecipient, string title, string htmlMsg)
    {
        Debug.WriteLine($"{nameof(FakeMailService)}.{nameof(SendMail)}");
    }
}