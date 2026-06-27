using Codeteam.Domain.Entities;

namespace Codeteam.Domain.Repositories
{
    public interface CompanyAssociationTypeRepository : IGenericRepository<CompanyAssociationType>
    {
        CompanyAssociationType SelectType(string typeName);
    }
}
