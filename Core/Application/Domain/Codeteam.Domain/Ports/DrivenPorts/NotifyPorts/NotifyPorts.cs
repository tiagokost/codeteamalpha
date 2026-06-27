namespace Codeteam.Domain.Ports.DrivenPorts.NotifyPorts
{
    public interface NotifyPorts : DrivenPort
    {
        void SendMail(string mailSender, string mailRecipient, string title, string htmlMsg);
    }
}
