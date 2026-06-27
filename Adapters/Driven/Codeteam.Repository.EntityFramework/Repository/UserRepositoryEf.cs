using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Repositories;
using Codeteam.Domain.Security;

namespace Codeteam.Repository.EntityFramework.Repository;
public class UserRepositoryEf : GenericRepositoryEF<User>, UserRepository
{
    public UserRepositoryEf(DbContext context) : base(context)
    {
    }
}