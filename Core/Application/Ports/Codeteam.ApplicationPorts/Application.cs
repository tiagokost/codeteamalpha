using System;
using System.Linq;
using Codeteam.Adapters;
using Codeteam.ApplicationPorts.Ports.Driven;
using Codeteam.Domain.Exceptions;
using SimpleInjector;

namespace Codeteam.ApplicationPorts
{
    public class Application
    {
        private Container _container => containerFactory.Invoke();
        private Func<Container> containerFactory;
        private Application(){}
        public Application(Func<Container> container, params PortAdapter[] portAdapters)
        {
            containerFactory = container;
            valid(portAdapters);
            portContainer = new PortContainer(()=>_container,
                portAdapters.Concat(InitializeDriverPorts()).ToArray());
        }

        private void valid(PortAdapter[] portAdapters)
        {
            if (portAdapters == null | portAdapters.Length == 0)
            {
                throw new DomainException("Ports must have at least one adapter.");
            }
        }

        private PortAdapter[] InitializeDriverPorts()
        {
            return [ new PortAdapter(new DomainPort(containerFactory), "domain", 1)];
        }

        public IDomainPort Domain => (IDomainPort)portContainer.GetForPortName("domain").Port;

        private readonly PortContainer portContainer;
    }
}
