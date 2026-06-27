using SimpleInjector;

namespace Codeteam.ApplicationPorts.Ports;

public interface IPort
{
    Container Container { get; }

    T GetService<T>() where T : class;
     
    IPort Initialize();
}