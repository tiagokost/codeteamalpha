using Codeteam.Domain.Entities;
using Codeteam.Domain.Process;
using Codeteam.Domain.Process.Filter;
using System.Collections.Generic;
using System.Linq;
using Codeteam.Domain.Repositories;
using Codeteam.Domain.Services.Base;

namespace Codeteam.Domain.Services.Impl
{
    public sealed class CompanyService : BaseService, Services.ICompanyService
    {
        private readonly CompanyRepository repository;
        private readonly CompanyAssociationTypeRepository associationRepository;
        private readonly CompanyCategoryRepository companyCategoryRepository;

        public CompanyService(CompanyRepository repository, CompanyAssociationTypeRepository associationTypeRepository,
            CompanyCategoryRepository companyCategoryRepository)
        {
            this.associationRepository = associationTypeRepository;
            this.repository = repository;
            this.companyCategoryRepository = companyCategoryRepository;
        }

        public ICollection<Company> Get(Company company)
        {
            var filterLambda = new MakerLambdaFilter<Company>(company);
            var filter = this.repository.SelectAsync(filterLambda.MakerWhereContainsFilter()).Result;
            return filter.ToList();
        }

        public ICollection<CompanyAssociationType> GetAssociationType(CompanyAssociationType type = null)
        {
            var filter = new MakerLambdaFilter<CompanyAssociationType>(type);
            return associationRepository.Select(filter.MakerWhereContainsFilter()).ToList();
        }

        public Company GetByName(Company company)
        {
            return this.repository.SelectByName(company);
        }

        public ICollection<CompanyCategory> GetCategories(CompanyCategory category = null)
        {
            var filter = new MakerLambdaFilter<CompanyCategory>(category);
            return companyCategoryRepository.Select(filter.MakerWhereContainsFilter()).ToList();
        }

        public void RegisterCompanyCategoryList(ICollection<CompanyCategory> companyCategory)
        {
            //TO-DO create process
            var transaction = associationRepository.BeginTransaction();
            foreach (var type in companyCategory)
            {
                companyCategoryRepository.Insert(type);
            }
            associationRepository.CommitTransaction(transaction);
        }

        public void RegisterCompanyTypeList(ICollection<CompanyAssociationType> companyAssociationType)
        {
            //TO-DO create process
            var transaction = associationRepository.BeginTransaction();
            foreach (var type in companyAssociationType)
            {
                associationRepository.Insert(type);
            }
            associationRepository.CommitTransaction(transaction);

        }

        public void RegisterNewCompany(Company company)
        {
            DomainProcessFlow<Company> domainProcessExecutor =
                new();

            var registerNewCompany = new RegisterNewCompanyProcess(
                company, repository, associationRepository, companyCategoryRepository);

            domainProcessExecutor
                .RegisterProcess(registerNewCompany)
                .OnSuccess((e) =>
                {

                })
                .OnError((e) =>
                {
                    this.ValidationResult = company?.GetValidation();
                    throw e;
                })
                .Execute();
        }

        public void RemoveCompany(Company company)
        {
            DomainProcessFlow<Company> domainProcessExecutor = new();

            var removeCompany = new RemoveCompanyProcess(
                company, repository);

            domainProcessExecutor
                .RegisterProcess(removeCompany)
                .OnSuccess((e) =>
                {

                })
                .OnError((e) =>
                {
                    this.ValidationResult = company?.GetValidation();
                    throw e;
                })
                .Execute();
        }

        public void RemoveCompanyCategoryList(CompanyCategory[] companyCategories)
        {
            if (companyCategories == null) return;
            foreach (var category in companyCategories)
            {
                var process = new RemoveCompanyCategoryProcess(category, companyCategoryRepository);
                process.Execute();
            }
        }

        public void RemoveCompanyTypeList(CompanyAssociationType[] companyAssociationTypes)
        {
            if (companyAssociationTypes == null) return;
            foreach (var type in companyAssociationTypes)
            {
                var process = new RemoveCompanyAssociateTypeProcess(type, associationRepository);
                process.Execute();
            }
        }
    }
}
