using Codeteam.Domain.Entities;

namespace Codeteam.Domain.Repositories
{
    public interface CompanyCategoryRepository : IGenericRepository<CompanyCategory>
    {
        CompanyCategory SelectCategory(string name);
    }
}
