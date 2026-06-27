using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using System;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    public class RemoveCompanyProcess : DomainProcessImpl<Company>
    {
        private readonly CompanyRepository repository;
        private Guid transaction;

        public RemoveCompanyProcess(DomainObject domainObject,
            CompanyRepository repository) : base(domainObject)
        {
            this.repository = repository;
        }

        public override bool ProcessResultValidate()
        {
            var exists = repository.SelectAsync(((Company)this.domainObject).CompanyId);
            return exists.Result == null;
        }

        protected override void OnExecute()
        {
            var company = (Company)this.domainObject;
            if (company == null)
                throw new DomainException();
            
            this.transaction = repository.BeginTransaction();
            var companyExists = repository.SelectFirst(x => x.CompanyId == company.CompanyId);
            if (companyExists == null)
                throw new DomainException();
            repository.Delete(companyExists);
            repository.Commit();
            repository.CommitTransaction(this.transaction);
        }

        protected override void OnRollBack()
        {
            repository.RollbackTransaction(this.transaction);
        }
    }
}
