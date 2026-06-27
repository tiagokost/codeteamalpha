using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{
    public class CompanyCategoryRepositoryImpl : GenericRepositoryImpl<CompanyCategory>, CompanyCategoryRepository
    {
        public void Init()
        {
            throw new System.NotSupportedException();
        }

        public void Create(Company company)
        {
            throw new System.NotImplementedException();
        }

        public CompanyCategory SelectCategory(string name)
        {
            throw new System.NotImplementedException();
        }
    }
}
