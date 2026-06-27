using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class CompanyRepositoryHb : GenericRepositoryHb<Company>, CompanyRepository
    {

        public CompanyRepositoryHb(ISession session)
            :base(session)
        {
        }

        public void Create(Company company)
        {
            company.Type =  base._session.Get<CompanyAssociationType>(company.Type.Description);
            base.Insert(company);
        }

        public Company SelectByName(Company company)
        {
            return base.SelectFirst(x => x.Name == company.Name);
        }

        public void Init()
        {
            //

        }
    }
}
