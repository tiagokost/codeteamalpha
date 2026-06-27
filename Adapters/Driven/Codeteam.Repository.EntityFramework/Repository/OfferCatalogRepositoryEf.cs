using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.EntityFramework.Repository;

public class OfferCatalogRepositoryEf : GenericRepositoryEF<OfferCatalog>, OfferCatalogRepository
{
    public OfferCatalogRepositoryEf(DbContext context) : base(context)
    {
    }

    public IEnumerable<OfferCatalog> SelectFromTenant(Tenant tenant)
    {
        throw new NotImplementedException();
    }
}