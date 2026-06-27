using System;
using System.Threading.Tasks;
using Codeteam.Domain.Entities;


namespace Codeteam.Domain.Services
{
    public interface ITenantService
    {
        void RegisterNewTenant(Tenant tenant);
        Task<Tenant> GetAsync(Tenant tenant);
        Task<Tenant> Get(Guid tenantId);
    }
}
