using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using System;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    public class RemoveCompanyCategoryProcess : DomainProcessImpl<CompanyCategory>
    {
        private readonly CompanyCategoryRepository repository;
        private Guid transaction;

        public RemoveCompanyCategoryProcess(DomainObject domainObject,
            CompanyCategoryRepository repository) : base(domainObject)
        {
            this.repository = repository;
        }

        public override bool ProcessResultValidate()
        {
            return repository.SelectCategory(((CompanyCategory)this.domainObject).Name) == null;
        }

        protected override void OnExecute()
        {
            var category = (CompanyCategory)this.domainObject;
            if (category == null)
                throw new DomainException();
            category = repository.SelectCategory(category.Name);
            if (category == null) return;
            this.transaction = repository.BeginTransaction();
            repository.Delete(category);
            repository.Commit();
            repository.CommitTransaction(this.transaction);
        }

        protected override void OnRollBack()
        {
            repository.RollbackTransaction(this.transaction);
        }
    }
}
