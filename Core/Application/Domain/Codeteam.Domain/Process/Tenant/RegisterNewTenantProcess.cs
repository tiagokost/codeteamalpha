using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process.Base;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    internal class RegisterNewTenantProcess : DomainProcessImpl<Tenant>, DomainProcess
    {
        private readonly IGenericRepository<Tenant> repository;

        public RegisterNewTenantProcess(Tenant tenant,IGenericRepository<Tenant> repository)
            : base(tenant)
        {
            this.repository = repository;
        }

        protected override void OnExecute()
        {
            if (this.domainObject == null)
                throw new EntityValidateException("Invalid object.");

            var tenant = this.domainObject as Tenant;

            tenant.Validate();

            var transaction = repository.BeginTransaction();
            repository.Insert(tenant);
            repository.CommitTransaction(transaction);

            base.OnExecute();
        }

    }
}
