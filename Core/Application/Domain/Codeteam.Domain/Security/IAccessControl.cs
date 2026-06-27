namespace Codeteam.Domain.Security
{
    public interface IAccessControl
    {
        UserAuthResult Logon(User user);
    }
}
