using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using System;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    public class RemoveCompanyAssociateTypeProcess : DomainProcessImpl<CompanyAssociationType>
    {
        private readonly CompanyAssociationTypeRepository associationTypeRepository;
        private Guid transaction;

        public RemoveCompanyAssociateTypeProcess(DomainObject domainObject,
            CompanyAssociationTypeRepository associationTypeRepository) : base(domainObject)
        {
            this.associationTypeRepository = associationTypeRepository;
        }

        public override bool ProcessResultValidate()
        {
            return associationTypeRepository.SelectType(((CompanyAssociationType)this.domainObject).Description) == null;
        }

        protected override void OnExecute()
        {
            var type = (CompanyAssociationType)this.domainObject;
            if (type == null)
                throw new DomainException();
            type = associationTypeRepository.SelectType(type.Description);
            if (type == null) return;
            this.transaction = associationTypeRepository.BeginTransaction();
            associationTypeRepository.Delete(type);
            associationTypeRepository.Commit();
            associationTypeRepository.CommitTransaction(this.transaction);
        }

        protected override void OnRollBack()
        {
            associationTypeRepository.RollbackTransaction(this.transaction);
        }
    }
}
