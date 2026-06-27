using Codeteam.Domain.Security;
using Codeteam.Domain.Services;

namespace Codeteam.ApplicationPorts.Ports.Driven;

public interface ISecurityPort : IDrivenPort
{
    IAccessControl AccessControl { get; }
    ISecurityService Security { get; }
    IUserService User { get; }
    
}