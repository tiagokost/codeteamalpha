using System.Linq;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{

    public class CompanyRepositoryImpl : GenericRepositoryImpl<Company>, CompanyRepository
    {
        public Company SelectByName(Company company)
        {
            return repository.FirstOrDefault(x => x.Name.Equals(company.Name));
        }

        public void Init()
        {
            throw new System.NotSupportedException();
        }

        public void Create(Company company)
        {
            throw new System.NotImplementedException();
        }
    }
}
