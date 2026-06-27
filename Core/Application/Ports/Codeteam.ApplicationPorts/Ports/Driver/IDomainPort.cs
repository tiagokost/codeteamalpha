using Codeteam.Domain.Integration;
using Codeteam.Domain.Services;

namespace Codeteam.ApplicationPorts.Ports.Driven;

public interface IDomainPort : IDrivenPort
{
    ISecurityPort Security { get; }
    ICompanyService Company { get; }
    ITenantService Tenant { get; }
    IMessageService Message { get; }
    
}