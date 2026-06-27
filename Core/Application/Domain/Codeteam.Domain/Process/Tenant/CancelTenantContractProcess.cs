using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    public class CancelTenantContractProcess : DomainProcessImpl<Tenant>
    {
        private readonly TenantRepository repository;

        public CancelTenantContractProcess(DomainObject domainObject, TenantRepository repository) : base(domainObject)
        {
            this.repository = repository;
        }
        protected override void OnExecute()
        {
            var transaction = repository.BeginTransaction();

            var tenant = (Tenant)domainObject;
            if (tenant == null)
                throw new DomainException("Invalid object Tenant.");
            tenant = repository.Select(tenant.TenantId);
            if (tenant == null)
                throw new DomainException("Tenant not found.");
            tenant.Active = false;
            //tenant.History.Add(new ContractHistory
            //{
            //    DateCreateHistory = DateTime.Now,
            //    Active = false,
            //    AlterDate = DateTime.Now,
            //    DateContractCancel = DateTime.Now,
            //    Tenant = tenant,
            //    InfoHistory = "cancel"
            //});

            repository.Update(tenant);

            repository.CommitTransaction(transaction);
        }

        public override bool ProcessResultValidate()
        {
            var tenant = repository.Select(((Tenant)domainObject).TenantId);
            if (tenant == null)
                throw new DomainProcessException("Error");
            if(tenant.Contract.State != ContractState.Canceled )
            {
                throw new DomainProcessException("Error");
            }
            return true;
        }
    }
}
