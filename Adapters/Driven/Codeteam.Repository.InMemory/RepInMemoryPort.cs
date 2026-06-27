using System;
using Codeteam.ApplicationPorts.Ports;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;
using Codeteam.Repository.InMemory.Repository;
using SimpleInjector;

namespace Codeteam.Repository.InMemory
{
    public class RepInMemoryPort : DefaultPort, IDrivenPort
    {
        public RepInMemoryPort(Func<Container> container) : base(container)
        {
        }

        public override IPort Initialize()
        {
            Container.Register<CompanyRepository, CompanyRepositoryImpl>();
            Container.Register<CompanyAssociationTypeRepository, CompanyAssociationTypeRepositoryImpl>();
            Container.Register<CompanyCategoryRepository, CompanyCategoryRepositoryImpl>();
            Container.Register<UserRepository, UserRepositoryImpl>();
            Container.Register<TenantRepository, TenantRepositoryImpl>();
            Container.Register<IGenericRepository<Tenant>, GenericRepositoryImpl<Tenant>>();
            Container.Register<OfferCatalogRepository, OfferCatalogRepositoryImpl>();
            return this;
        }
    }
}
