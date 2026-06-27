using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Repositories;
using Codeteam.Domain.Security;
using Codeteam.Domain.Services;
using Codeteam.Domain.Services.Base;

namespace Codeteam.Domain.Ports.Services
{
    public sealed class UserService : BaseService, Domain.Services.IUserService
    {
        private readonly UserRepository repository;
        private readonly List<UserGroup> data;
        public UserService(UserRepository repository)
        {
            this.repository = repository;
            this.data = new List<UserGroup>();
        }

        public async Task<User> GetUserByIdentity(User user)
        {
            IList<User> all = (IList<User>)await this.repository.SelectAsync(x => x.Login == user.Login);
            return all.FirstOrDefault();
        }

        public void Logon(User user)
        {
            throw new System.NotImplementedException();
        }

        public void RegisterNewUser(User user)
        {
            this.repository.Insert(user);
            this.repository.Commit();
        }

        public ICollection<UserGroup> UserProfile(User user)
        {
            throw new DomainException();
        }
    }
}
