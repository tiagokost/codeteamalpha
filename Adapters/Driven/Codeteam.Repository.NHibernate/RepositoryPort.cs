using System;
using Codeteam.ApplicationPorts.Ports;
using Codeteam.Domain.Repositories;
using Codeteam.Repository.NHibernate.Repository;
using NHibernate;
using SimpleInjector;

namespace Codeteam.Repository.NHibernate
{
    public class RepositoryPort : DefaultPort, IDrivenPort
    {
        private ISession session;
        public RepositoryPort(ISession session,Func<Container> container) : base(container)
        {
            this.session = session;
        }
        public override IPort Initialize()
        {
            Container.RegisterInstance<ISession>(session);
            Register<CompanyRepository, CompanyRepositoryHb>();
            Register<UserRepository, UserRepositoryHb>();
            Register<TenantRepository, TenantRepositoryHb>();
            Register<CompanyAssociationTypeRepository, CompanyAssociationTypeRepositoryHb>();
            Register<CompanyCategoryRepository, CompanyCategoryRepositoryHb>();
            Register<OfferCatalogRepository, OfferCatalogRepositoryHb>();
            return this;
        }

    }
}
