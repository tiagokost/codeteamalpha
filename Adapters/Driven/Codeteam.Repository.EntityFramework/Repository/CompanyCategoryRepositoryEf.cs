using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.EntityFramework.Repository;
public class CompanyCategoryRepositoryEf : GenericRepositoryEF<CompanyCategory>, CompanyCategoryRepository
{
    public CompanyCategoryRepositoryEf(DbContext context) : base(context)
    {
    }

    public CompanyCategory SelectCategory(string name)
    {
        throw new NotImplementedException();
    }
}