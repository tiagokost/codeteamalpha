using System;
using SimpleInjector;
using Codeteam.ApplicationPorts.Ports;
using Codeteam.ApplicationPorts.Ports.Driven;
using Codeteam.Domain.Integration;

namespace Codeteam.Notify.Mail
{
    public class FakeMailPort : DefaultPort, IMessagePort
    {
        public FakeMailPort(Func<Container> container) : base(container)
        {
        }

        public override IPort Initialize()
        {
            Container.Register<IMessageService, FakeMailService>();
            return this;
        }
    }
}
