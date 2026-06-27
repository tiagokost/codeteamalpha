using System;
using System.Linq;
using Codeteam.Adapters;
using Codeteam.ApplicationPorts.Ports;
using SimpleInjector;

namespace Codeteam.ApplicationPorts
{
    public sealed class PortContainer
    {
        private readonly PortAdapter[] portAdapters;
        private Func<Container> containerFactory;
        private Container dependenceContainer => containerFactory.Invoke();
        public PortContainer(Func<Container> container, params PortAdapter[] adapterPorts)
        {
            portAdapters = adapterPorts;
            containerFactory = container;
            buildPorts();
        }

        public PortAdapter GetForPortName(string portName)
        {
            return portAdapters.First(adapter => adapter.AdapterName == portName);
        }

        private void buildPorts()
        {
            if (portAdapters != null)
            {
                foreach (IPort port in portAdapters.OrderBy(x=>x.Sequence).
                             Select<PortAdapter, object>(adapter => adapter.Port))
                {
                    port.Initialize();
                }
            }
            dependenceContainer.Verify();
        }
    }
}
