using System;
using Codeteam.ApplicationPorts.Ports;

namespace Codeteam.Adapters
{
    public class PortAdapter
    {
        public IPort Port { get; private set; }
        public string AdapterName { get; private set; }
        public int Sequence { get; private set; }
        public Type portType { get; private set; }

        public PortAdapter(IPort port, string adapterName): this(port, adapterName, 0)
        {
        }
        public PortAdapter(IPort port, string adapterName, int sequence)
        {
            Port = port;
            AdapterName = adapterName;
            portType = port.GetType();
            Sequence = sequence;
        }
    }
}
