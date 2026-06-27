using System;
using System.Collections.Generic;
using System.Linq;
using Codeteam.ApplicationPorts;
using Codeteam.ApplicationPorts.Ports;
using SimpleInjector;

namespace Codeteam.Adapters
{
    public class AdapterBuilder
    {
        public AdapterBuilder(Func<Container> container)
        {
             containerFactory = container;   
        }
        private ICollection<PortAdapter> portAdapters = new List<PortAdapter>();
        private readonly Func<Container> containerFactory;

        public AdapterBuilder With(IPort port, string name)
        {
            var any = portAdapters.Any(x => x.GetType().Name == port.GetType().Name);
            if (any)
                throw new System.Exception($"Type {portAdapters.GetType().Name} has already been registered."); 
            portAdapters.Add(new PortAdapter(port,name));
            return this;
        }

        public Application Build()
        {
            Application application = new Application(containerFactory, portAdapters.ToArray());
            return application;
        }

    }
}
