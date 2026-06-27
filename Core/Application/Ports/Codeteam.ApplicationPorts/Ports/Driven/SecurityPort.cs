using System;
using Codeteam.Domain.Ports.Services;
using Codeteam.Domain.Security;
using Codeteam.Domain.Services;
using SimpleInjector;

namespace Codeteam.ApplicationPorts.Ports.Driven;

public class SecurityPort : DefaultPort, ISecurityPort
{
    public SecurityPort(Func<Container> container) : base(container)
    {
    }

    public override IPort Initialize()
    {
        Register<IAccessControl, AccessControl>();
        Register<IUserService, UserService>();
        Register<ISecurityService, SecurityService>();
        return this;
    }
    public IAccessControl AccessControl => GetService<IAccessControl>();
    public ISecurityService Security => GetService<ISecurityService>();
    public IUserService User => GetService<IUserService>();
}