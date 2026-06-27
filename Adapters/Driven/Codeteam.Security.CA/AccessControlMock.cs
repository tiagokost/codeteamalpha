using System.Linq;
using Codeteam.Domain.Security;

namespace Codeteam.Security.CA
{
    public class AccessControlMock : IAccessControl
    {
        public AccessControlMock()
        {
            UserAuthorizationMock.Init();
        }
        public UserAuthResult Logon(User user)
        {
            var users = UserAuthorizationMock.GetAll();

            if (users.Any(x => x.Login == user.Login && x.Password == user.Password))
            {
                return new UserAuthResult(true);
            }

            return new UserAuthResult(false);
        }
    }
}
