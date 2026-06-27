using System;
using Codeteam.Domain.Integration;
using Codeteam.Domain.Ports.DriverPorts.Services.Impl;
using Codeteam.Domain.Ports.Services;
using Codeteam.Domain.Services;
using Codeteam.Domain.Services.Impl;
using SimpleInjector;

namespace Codeteam.ApplicationPorts.Ports.Driven
{
    public sealed class DomainPort : DefaultPort, IDomainPort
    {
        public DomainPort(Func<Container> container) : base(container)
        {
            
        }
        ISecurityPort IDomainPort.Security => GetService<ISecurityPort>();
        public ICompanyService Company => GetService<ICompanyService>();
        public ITenantService Tenant => GetService<ITenantService>();
        public IMessageService Message => GetService<IMessageService>();

        public override IPort Initialize()
        {
            Register<ICompanyService, CompanyService>();
            Register<IVoucherService, VoucherService>();
            Register<ITenantService, TenantService>();
            Register<IOfferCatalogService, OfferCatalogService>();
            return this;
        }

    }
}
