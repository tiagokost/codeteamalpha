using Microsoft.EntityFrameworkCore;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.EntityFramework.Repository;
public class TenantRepositoryEf : GenericRepositoryEF<Tenant>, TenantRepository
{
    public TenantRepositoryEf(DbContext context) : base(context)
    {
    }
}