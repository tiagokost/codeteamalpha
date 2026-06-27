using Codeteam.API.Mappers;
using Codeteam.Domain.Entities;
using System;

namespace Codeteam.API.Dto
{
    public class TenantDto
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public string ContactPhone { get; set; }
        public string ContactName { get; set; }

        public static implicit operator TenantDto(Tenant obj) => DomainMapper.Instance.Map<TenantDto>(obj);
        public static implicit operator Tenant(TenantDto obj) => DomainMapper.Instance.Map<Tenant>(obj);
        public static explicit operator String(TenantDto obj) => obj?.ToString();
    }
}
