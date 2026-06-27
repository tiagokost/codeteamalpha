namespace Codeteam.Domain.Security
{
    public class UserAuthResult
    {

        public UserAuthResult(bool authenticated)
        {
            this.Authenticated = authenticated;
        }

        public bool Authenticated { get; internal set; }
    }
}