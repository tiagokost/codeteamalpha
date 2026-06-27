using System;
using System.Threading.Tasks;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Process;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Ports.Services
{
    public sealed class TenantService : Domain.Services.ITenantService
    {
        private readonly IGenericRepository<Tenant> repository;

        public TenantService(TenantRepository repository)
        {
            this.repository = repository;
        }

        public Task<Tenant> Get(Guid tenantId)
        {
            return Task.Run(() => repository.Select(tenantId));
        }

        public Task<Tenant> GetAsync(Tenant tenant)
        {
            return Task.Run(()=>repository.SelectFirst(t => t.TenantId == tenant.TenantId));
        }
        public Task<Tenant> GetAsync(Guid tenantId)
        {
            return repository.SelectAsync(tenantId);
        }

        public void RegisterNewTenant(Tenant tenant)
        {
            DomainProcessFlow<Tenant> domainProcessExecutor = new();
            var registerNewTenant = new RegisterNewTenantProcess(tenant,repository);
            domainProcessExecutor
                .RegisterProcess(registerNewTenant)
                .OnSuccess((e) =>
                {
                  
                })
                .OnError((e) => throw e)
                .Execute();
        }
    }
}
