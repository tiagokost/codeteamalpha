using SimpleInjector;

namespace Codeteam.Domain.Ports.DrivenPorts
{
    public interface DrivenPort : Port
    {
        Port Initialize(Container container);
        T GetInstance<T>() where T : class;
    }
}
