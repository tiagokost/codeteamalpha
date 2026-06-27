using Codeteam.Domain.Entities;
using System;
using System.Collections.Generic;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{
    public class OfferCatalogRepositoryImpl : GenericRepositoryImpl<OfferCatalog>, OfferCatalogRepository
    {
        public IEnumerable<OfferCatalog> SelectFromTenant(Tenant tenant)
        {
            throw new NotImplementedException();
        }
    }
}
