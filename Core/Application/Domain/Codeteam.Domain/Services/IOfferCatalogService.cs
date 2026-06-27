using Codeteam.Domain.Entities;
using System.Collections.Generic;

namespace Codeteam.Domain.Services
{
    public interface IOfferCatalogService
    {
        IEnumerable<OfferCatalog> GetActiveOfferCatalogFromTenant(Tenant tenant);
    }
}

