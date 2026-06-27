using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class TenantRepositoryHb : GenericRepositoryHb<Tenant>, TenantRepository
    {
        public TenantRepositoryHb(ISession session) : base(session)
        {
        }
    }
}
