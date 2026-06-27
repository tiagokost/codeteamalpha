using Codeteam.Domain.Entities;
using System.Collections.Generic;

namespace Codeteam.Domain.Repositories
{
    public interface OfferCatalogRepository : IGenericRepository<OfferCatalog>
    {
        IEnumerable<OfferCatalog> SelectFromTenant(Tenant tenant);
    }
}
