using Microsoft.EntityFrameworkCore;
using Codeteam.ApplicationPorts.Ports;
using Codeteam.Domain.Repositories;
using Codeteam.Repository.EntityFramework.Repository;
using SimpleInjector;

namespace Codeteam.Repository.EntityFramework;

public class RepositoryPort : DefaultPort, IDrivenPort
{
    public RepositoryPort(Func<Container> container) : base(container)
    {
    }

    public override IPort Initialize()
    {
        Container.RegisterInstance<DbContext>(new DbContextEf());
        Container.Register<UserRepository, UserRepositoryEf>();
        Container.Register<TenantRepository, TenantRepositoryEf>();
        Container.Register<CompanyAssociationTypeRepository, CompanyAssociationTypeRepositoryEf>();
        Container.Register<CompanyCategoryRepository, CompanyCategoryRepositoryEf>();
        Container.Register<OfferCatalogRepository, OfferCatalogRepositoryEf>();
        Container.Register<CompanyRepository, CompanyRepositoryEf>();
        return this;
    }
}