using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.EntityFramework.Repository;
public class CompanyAssociationTypeRepositoryEf : GenericRepositoryEF<CompanyAssociationType>, CompanyAssociationTypeRepository
{
    public CompanyAssociationTypeRepositoryEf(DbContext context) : base(context)
    {
    }

    public CompanyAssociationType SelectType(string typeName)
    {
        throw new NotImplementedException();
    }
}