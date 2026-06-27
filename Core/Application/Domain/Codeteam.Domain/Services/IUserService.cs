using System.Collections.Generic;
using System.Threading.Tasks;
using Codeteam.Domain.Ports.DriverPorts;
using Codeteam.Domain.Security;


namespace Codeteam.Domain.Services
{
    public interface IUserService
    {
        ICollection<UserGroup> UserProfile(User user);
        void RegisterNewUser(User user);
        Task<User> GetUserByIdentity(User user);

        void Logon(User user);
    }
}
