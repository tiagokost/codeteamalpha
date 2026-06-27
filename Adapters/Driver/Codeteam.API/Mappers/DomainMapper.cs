using AutoMapper;
using Codeteam.API.Dto;
using Codeteam.Domain.Entities;

namespace Codeteam.API.Mappers
{
    public class DomainMapper
    {
        private readonly MapperConfiguration mapperConfig;

        public DomainMapper()
        {
            this.mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Company, CompanyDto>();
                 //.ForMember(fld => fld.Category, opt => opt.MapFrom(src => src.Category.Name));
                cfg.CreateMap<CompanyDto, Company>();
                cfg.CreateMap<TenantDto, Tenant>();

            }) ;
        }

        public MapperConfiguration Config => mapperConfig;


        private static IMapper _instance;
        public static IMapper Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DomainMapper().Config.CreateMapper();
                return _instance;
            }
        }
    }
}
