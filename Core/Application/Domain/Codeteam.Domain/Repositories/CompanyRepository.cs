using Codeteam.Domain.Entities;

namespace Codeteam.Domain.Repositories
{
    public interface CompanyRepository : IGenericRepository<Company>
    {
        void Init();
        Company SelectByName(Company company);
        void Create(Company company);
    }
}
