using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.EntityFramework.Repository;
public class CompanyRepositoryEf : GenericRepositoryEF<Company>, CompanyRepository
{
    public CompanyRepositoryEf(DbContext context) : base(context)
    {
    }

    public void Init()
    {
        throw new NotImplementedException();
    }

    public Company SelectByName(Company company)
    {
        throw new NotImplementedException();
    }

    public void Create(Company company)
    {
        throw new NotImplementedException();
    }
}