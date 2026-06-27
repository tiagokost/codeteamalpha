using Codeteam.Domain.Entities;
using System.Collections.Generic;

namespace Codeteam.Domain.Services
{
    public interface ICompanyService
    {
        void RegisterNewCompany(Company company);
        Company GetByName(Company company);

        void RegisterCompanyTypeList(ICollection<CompanyAssociationType> companyAssociationType);
        void RegisterCompanyCategoryList(ICollection<CompanyCategory> companyCategory);
        void RemoveCompanyCategoryList(CompanyCategory[] companyCategories);
        void RemoveCompanyTypeList(CompanyAssociationType[] companyAssociationTypes);
        void RemoveCompany(Company company);
        ICollection<Company> Get(Company company);
        ICollection<CompanyCategory> GetCategories(CompanyCategory category = null);
        ICollection<CompanyAssociationType> GetAssociationType(CompanyAssociationType type = null);
    }
}
