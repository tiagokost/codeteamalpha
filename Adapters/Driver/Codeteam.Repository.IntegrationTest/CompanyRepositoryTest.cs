using Codeteam.Domain.Entities;
using NUnit.Framework;
using System;
using System.Linq;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.IntegrationTests
{
    public class CompanyRepositoryTest
    {
        private CompanyRepository companyRepository;
        private CompanyCategoryRepository companyCategoryRepository;
        private CompanyAssociationTypeRepository companyAssociationTypeRepository;

        [SetUp]
        public void Setup()
        {
            companyCategoryRepository.Insert(new CompanyCategory( "STORE"));
            companyAssociationTypeRepository.Insert(new CompanyAssociationType("PLATFORM"));
        }

        [TearDown]public void Dispose()
        {
            var company = companyRepository.Filter().Where(x=>x.Category.Name=="STORE" || x.Type.Description=="PLATFORM").ToArray();
            foreach (var item in company)
            {
                companyRepository.Delete(item);
            }
            var STORE = companyRepository.Filter().Where(x=>x.Category.Name=="STORE").ToArray();
            var PLATFORM = companyAssociationTypeRepository.Filter().Where(x=>x.Description =="PLATFORM");
        }

        [Test]
        public void SaveCompanyInCategory()
        {
            var company = new Company()
            {
                CompanyId = Guid.NewGuid(),
                Name = "Codeteam Company",
                CorporateName = "Codeteam Soft Ltda",
                CompanyAddress = null,
                DocumentoLegalRepresentative = "191920019",
                NameLegalRepresentative = "Tiago C. Silva",
                Active = true,
                AlterDate = System.DateTime.Now,
                Type = "PLATFORM",
                Category = "STORE"
            };
        }

        [Test]
        public void SaveCompany()
        {
            var company = new Company()
            {
                CompanyId = Guid.NewGuid(),
                Name = "Codeteam Company",
                CorporateName = "Codeteam Soft Ltda",
                CompanyAddress = null,
                DocumentoLegalRepresentative = "191920019",
                NameLegalRepresentative = "Tiago C. Silva",
                Active = true,
                AlterDate = System.DateTime.Now,
                Type = "PLATFORM"
            };
        }

        [Test]
        public void NotDuplicatedValueCompany()
        {
            Company company = returnMockValidObjectCompany();

            var companyEquals = new Company()
            {
                CompanyId = company.CompanyId,
                Name = "Codeteam Company",
                CorporateName = "Codeteam Soft Ltda",
                CompanyAddress = null,
                DocumentoLegalRepresentative = "191920019",
                NameLegalRepresentative = "Tiago C. Silva",
                Active = true,
                Type = "PLATFORM",
                AlterDate = System.DateTime.Now
            };

        }

        private static Company returnMockValidObjectCompany()
        {
            return new Company()
            {
                CompanyId = Guid.NewGuid(),
                Name = "Codeteam Company",
                CorporateName = "Codeteam Soft Ltda",
                CompanyAddress = null,
                DocumentoLegalRepresentative = "191920019",
                NameLegalRepresentative = "Tiago C. Silva",
                Active = true,
                AlterDate = System.DateTime.Now,
                Type = "PLATFORM"
            };
        }


    }
}