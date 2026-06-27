using Codeteam.Domain.Repositories;
using Codeteam.Domain.Security;

namespace Codeteam.Repository.InMemory.Repository
{
    public class UserRepositoryImpl : GenericRepositoryImpl<User>, UserRepository
    {
    }
}
