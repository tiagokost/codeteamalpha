using System.Linq;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{
    public class TenantRepositoryImpl : GenericRepositoryImpl<Tenant>, TenantRepository
    {
        public void Init()
        {
            throw new System.NotSupportedException();
        }

    }
}
