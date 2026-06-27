using Codeteam.API.Mappers;
using Codeteam.Domain.Entities;
using System;

namespace Codeteam.API.Dto
{
    public class CompanyDto
    {
        private Guid companyId;

        public CompanyDto(Guid companyId)
        {
            this.companyId = companyId;
        }

        public Guid CompanyId { get { return companyId; } }
        public string Name { get; set; }
        public string NameLegalRepresentative { get; set; }
        public string CorporateName { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }

        public static implicit operator CompanyDto(Company obj) => DomainMapper.Instance.Map<CompanyDto>(obj);
        public static implicit operator Company(CompanyDto obj) => DomainMapper.Instance.Map<Company>(obj);
        public static explicit operator String(CompanyDto obj) => obj?.Name;
    }
}
