using Codeteam.Domain.Entities;
using NHibernate;
using System;
using System.Collections.Generic;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class OfferCatalogRepositoryHb
        : GenericRepositoryHb<OfferCatalog>
        , OfferCatalogRepository

    {
        public OfferCatalogRepositoryHb(ISession session) : base(session)
        {
        }

        public IEnumerable<OfferCatalog> SelectFromTenant(Tenant tenant)
        {
            throw new NotImplementedException();
        }
    }
}
