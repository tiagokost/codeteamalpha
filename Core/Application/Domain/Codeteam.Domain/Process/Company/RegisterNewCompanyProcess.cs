using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Repositories;

namespace Codeteam.Domain.Process
{
    internal class RegisterNewCompanyProcess : DomainProcessImpl<Company>
    {
        private readonly CompanyRepository repository;
        private readonly CompanyAssociationTypeRepository associationTypeRepository;
        private readonly CompanyCategoryRepository categoryRepository;

        public RegisterNewCompanyProcess(Company company, CompanyRepository repository
            , CompanyAssociationTypeRepository associationTypeRepository
            , CompanyCategoryRepository categoryRepository)
            : base(company)
        {
            this.categoryRepository = categoryRepository;
            this.associationTypeRepository = associationTypeRepository;
            this.repository = repository;
        }

        public override bool ProcessResultValidate()
        {
            var company = this.domainObject as Company;
            return repository.SelectFirst(x => x.Name == company.Name && company.CompanyId == x.CompanyId) != null;
        }

        protected override void OnExecute()
        {
            var transaction = repository.BeginTransaction();
            if (this.domainObject == null)
                throw new DomainException();

            var company = this.domainObject as Company;
            company.Active = true;
            company.AlterDate = DateTime.Now;

            if (company.CompanyId == Guid.Empty)
                company.CompanyId = Guid.NewGuid();

            var exist = repository.SelectFirst(o => o == company);
            if (exist != null) throw new DomainException("Duplicated object.");

            company.Validate();
            if (company.Type != null)
                company.Type = associationTypeRepository.SelectType(company.Type.Description);
            if (company.Type == null)
                throw new DomainException("Type is not a valid value.");

            if (company.Category != null)
            {
                company.Category = categoryRepository.SelectCategory(company.Category.Name);
                if (company.Category == null)
                    throw new DomainException("Category is not a valid value.");
            }
            repository.Create(company);
            repository.CommitTransaction(transaction);
        }

    }
}
