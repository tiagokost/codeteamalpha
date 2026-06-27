using Codeteam.API.Dto;
using Codeteam.Domain.Entities;
using NUnit.Framework;

namespace Codeteam.APITests
{
    public class DtoMappersTest
    {
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void ConvertCompanyDtoToCompany()
        {
            var companyDto = new CompanyDto(System.Guid.NewGuid());
            companyDto.Name = "Name";
            companyDto.NameLegalRepresentative = "NameLegal";
            companyDto.Type = "ASSOCIATED";
            companyDto.Category = "CATEGORY";

            var company = ((Company)companyDto);
            Assert.That(company,Is.Not.Null);
            Assert.That(company.Name,Is.EqualTo( companyDto.Name));
            Assert.That(company.NameLegalRepresentative, Is.EqualTo( companyDto.NameLegalRepresentative));
            Assert.That(company.Type.Description, Is.EqualTo( companyDto.Type));
            Assert.That(company.CompanyId, Is.EqualTo( companyDto.CompanyId));
            Assert.That(company.Category.Name,  Is.EqualTo(companyDto.Category));
        }

        [Test]
        public void ConvertCompanyToCompanyDto()
        {
            var company = new Company();
            company.CompanyId = System.Guid.NewGuid();
            company.Name = "Name";
            company.NameLegalRepresentative = "NameLegal";
            company.Type = "ASSOCIATED";
            company.Category = "CATEGORY";

            var companyDto = ((CompanyDto)company);
            Assert.That(company, Is.Not.Null);
            Assert.That(company.Name, Is.EqualTo( companyDto.Name));
            Assert.That(company.NameLegalRepresentative, Is.EqualTo(companyDto.NameLegalRepresentative));
            Assert.That(company.Type.Description, Is.EqualTo(companyDto.Type));
            Assert.That(company.CompanyId, Is.EqualTo(companyDto.CompanyId));
            Assert.That(company.Category.Name, Is.EqualTo(companyDto.Category));
        }
    }

}