using NUnit.Framework;
using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using System.Linq;
using System.Collections.Generic;
using Codeteam.Domain.Services;
using Codeteam.Domain.Services.Base;

namespace Codeteam.ApplicationTests
{
    public class CompanyServiceTest : BaseTest
    {
        private ICompanyService companyService;

        [SetUp]
        public void Setup()
        {
            companyService = application.Domain.Container.GetInstance<ICompanyService>();
            companyService.RegisterCompanyCategoryList(new CompanyCategory[] { "RESTAURANT" });
            companyService.RegisterCompanyTypeList(new CompanyAssociationType[] { "PLATFORM", "ASSOCIATED" });
        }
        [TearDown]
        public void Dispose()
        {
            companyService.RemoveCompanyCategoryList(new CompanyCategory[] { "RESTAURANT" });
            companyService.RemoveCompanyTypeList(new CompanyAssociationType[] { "PLATFORM", "ASSOCIATED" });
        }

        [Test]
        public void SuccessRegisterCompany()
        {
            var company = returnMockValidObjectCompany();
            companyService.RegisterNewCompany(company);
            companyService.RemoveCompany(company);
            Assert.Pass();

        }

        [Test]
        public void ValidCompanyRequiredFields()
        {
            List<ValidationMessage> domainValidationResult = null;
            var company = new Company() { Name = "Company instance" };

            try
            {
                companyService.RegisterNewCompany(company);

            }
            catch (Exception ex)
            {
                Assert.That(ex.GetType() == typeof(DomainException));
            }

            Assert.That(company.GetValidation().Any(message => message == "Corporate Name is required."),Is.True);
            Assert.That(company.GetValidation().Any(message => message == "Legal Representant is required."),Is.True);
            Assert.That(company.GetValidation().Any(message => message == "Document of Legal Representant is required."),Is.True);
        }

        [Test]
        public void OnNullInRegisterCompany()
        {
            Assert.Throws<DomainException>(() => companyService.RegisterNewCompany(null));
        }

        [Test]
        public void CompanyNameContainsSpecialChar()
        {
            var company = new Company();
            company.Name = "$@#$#$#@";
            Assert.Throws<DomainException>(() => companyService.RegisterNewCompany(company));
        }

        [Test]
        public void OnDuplicatedRegisterCompany()
        {
            var company = returnMockValidObjectCompany();
            company.Name = "Duplicated Company";
            companyService.RegisterNewCompany(company);
            Assert.Throws<DomainException>(() => companyService.RegisterNewCompany(company));
            companyService.RemoveCompany(company);
        }

        [Test]
        public void ActiveCompanyOnRegister()
        {
            var company = returnMockValidObjectCompany();
            companyService.RegisterNewCompany(company);
            Assert.That(company.Active,Is.True);
            companyService.RemoveCompany(company);
        }
        [Test]
        public void GetCompanyByName()
        {
            var company = returnMockValidObjectCompany();
            company.Name = "Active Company";

            companyService.RegisterNewCompany(company);

            var companyB = companyService.GetByName(company);
            if (companyB == null)
                Assert.Throws<NullReferenceException>(() => { }, "Object not found.");

            Assert.That(companyB.Name, Is.EqualTo(company.Name));

            companyService.RemoveCompany(companyB);

        }

        [Test]
        public void FilterCompany()
        {
            var companyOne = returnMockValidObjectCompany();
            companyOne.Name = "Company One";
            companyOne.Type = "ASSOCIATED";
            var companyTwo = returnMockValidObjectCompany();
            companyTwo.Name = "Company Two";
            var companyTree = returnMockValidObjectCompany();
            companyTree.Name = "Company Tree";
            var companyFour = returnMockValidObjectCompany();
            companyFour.Name = "Company Four";

            companyService.RegisterNewCompany(companyOne);
            companyService.RegisterNewCompany(companyTwo);
            companyService.RegisterNewCompany(companyTree);
            companyService.RegisterNewCompany(companyFour);
            try
            {

                var filter = new Company
                {
                    Name = "Two"
                };

                var result = companyService.Get(filter);
                Assert.That(result.Count == 1,Is.True);
                Assert.That(result.First().Name.Contains("Two"), Is.True);
                filter.Name = "Company";

                result = companyService.Get(filter);
                Assert.That(result.Count,Is.EqualTo(4));

                filter = new();
                filter.Type = "PLATFORM";

                result = companyService.Get(filter);
                Assert.That(result.Count,Is.EqualTo(3));

                filter.Type = "ASSOCIATED";
                result = companyService.Get(filter);
                Assert.That(result.Count,Is.EqualTo( 1));

                filter.Name = "Company";
                result = companyService.Get(filter);
                Assert.That(result.Count, Is.EqualTo( 1));
            }
            finally
            {
                companyService.RemoveCompany(companyOne);
                companyService.RemoveCompany(companyTwo);
                companyService.RemoveCompany(companyTree);
                companyService.RemoveCompany(companyFour);
            }
        }

        [Test]
        public void CompanyTypeIsRequired()
        {
            var company = returnMockValidObjectCompany();
            company.Type = null;
            Assert.Throws<DomainException>(() => companyService.RegisterNewCompany(company));
            Assert.That(company.GetValidation().Any(msg => msg.Equals("Company Type is required.")), Is.True);
        }

        [Test]
        public void GetInsertedCompany()
        {
            var company = returnMockValidObjectCompany();
            company.Type = new CompanyAssociationType("PLATFORM");
            companyService.RegisterNewCompany(company);
            Assert.That(companyService.GetByName(company),Is.Not.Null);
            Assert.That(companyService.GetByName(company).Name, Is.EqualTo( company.Name));
            Assert.That(companyService.GetByName(company).Type?.Description, Is.EqualTo( "PLATFORM"));
            companyService.RemoveCompany(company);
        }

        [Test]
        public void DefineCompanyCategory()
        {
            var company = returnMockValidObjectCompany();
            company.Category = "RESTAURANT";
            companyService.RegisterNewCompany(company);
            company = companyService.GetByName(company);
            Assert.That( company.Category.Name.ToString(), Is.EqualTo("RESTAURANT"));

            companyService.RemoveCompany(company);
        }

        [Test]
        public void ListCategories()
        {
            var categories = companyService.GetCategories();

            Assert.That(categories.Count, Is.EqualTo( 1));

            categories = companyService.GetCategories(new CompanyCategory() { Name = "REST" });

            Assert.That(categories.Count, Is.EqualTo( 1));

            categories = companyService.GetCategories(new CompanyCategory() { Name = "xyz" });

            Assert.That(categories.Count, Is.EqualTo(0));

        }

        [Test]
        public void ListAssociationType()
        {
            var types = companyService.GetAssociationType();

            Assert.That(types.Count,Is.EqualTo( 2));

            types = companyService.GetAssociationType(new CompanyAssociationType() { Description = "ASSOCI" });

            Assert.That(types.Count,Is.EqualTo( 1));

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
                Type = "PLATFORM",
                AlterDate = System.DateTime.Now
            };
        }
    }
}