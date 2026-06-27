using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    internal class RegisterNewCompanyAssociationTypeProcess : DomainProcessImpl<CompanyAssociationType>
    {
        private readonly CompanyAssociationTypeRepository repository;

        public RegisterNewCompanyAssociationTypeProcess(CompanyAssociationType type, CompanyAssociationTypeRepository repository)
            : base(type)
        {
            this.repository = repository;
        }

        public override bool ProcessResultValidate()
        {
            var companyAssociationType = this.domainObject as CompanyAssociationType;
            return repository.SelectFirst(x => x.Description == companyAssociationType.Description) != null;
        }

        protected override void OnExecute()
        {
            var transaction = repository.BeginTransaction();
            
            if (this.domainObject == null)
                throw new DomainException();
            
            var companyAssociationType = this.domainObject as CompanyAssociationType;
            companyAssociationType.Active = true;
            companyAssociationType.AlterDate = DateTime.Now;

            var exist = repository.SelectFirst(o=>o==companyAssociationType);
            if (exist != null) throw new DomainException("Duplicated object.");

            companyAssociationType.Validate();
            repository.Insert(companyAssociationType);
            repository.CommitTransaction(transaction);
        }

    }
}
