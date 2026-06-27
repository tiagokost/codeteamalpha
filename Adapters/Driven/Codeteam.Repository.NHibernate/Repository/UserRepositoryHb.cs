using Codeteam.Domain.Repositories;
using Codeteam.Domain.Security;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class UserRepositoryHb : GenericRepositoryHb<User>, UserRepository
    {
        public UserRepositoryHb(ISession session) : base(session)
        {
        }
    }
}
