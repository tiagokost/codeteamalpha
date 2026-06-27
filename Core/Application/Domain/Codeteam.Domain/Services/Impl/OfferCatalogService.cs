using Codeteam.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using Codeteam.Domain.Repositories;
using Codeteam.Domain.Services;
using Codeteam.Domain.Services.Base;

namespace Codeteam.Domain.Ports.DriverPorts.Services.Impl
{
    public class OfferCatalogService : BaseService, Domain.Services.IOfferCatalogService
    {
        private readonly OfferCatalogRepository offerCatalogRepository;

        public OfferCatalogService(OfferCatalogRepository offerCatalogRepository)
        {
            this.offerCatalogRepository = offerCatalogRepository;
        }

        public IEnumerable<OfferCatalog> GetActiveOfferCatalogFromTenant(Tenant tenant)
        {
            return offerCatalogRepository.SelectFromTenant(tenant)
                .Where(tenant=>tenant.Active);
        }

    }
}
