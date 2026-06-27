using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{
    public class CompanyAssociationTypeRepositoryImpl : GenericRepositoryImpl<CompanyAssociationType>, 
        CompanyAssociationTypeRepository
    {
        public void Init()
        {
            throw new System.NotSupportedException();
        }

        public CompanyAssociationType SelectType(string typeName)
        {
            throw new System.NotImplementedException();
        }
    }
}
