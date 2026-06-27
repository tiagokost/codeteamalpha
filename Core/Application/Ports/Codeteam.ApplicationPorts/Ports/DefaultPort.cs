using System;
using SimpleInjector;

namespace Codeteam.ApplicationPorts.Ports;

public abstract class DefaultPort : IPort
{
    private Func<Container> _container;
    public Container Container => _container?.Invoke();

    protected DefaultPort(Func<Container> container)
    {
        _container = container;
    }

    public T GetService<T>() where T : class
    {
        return Container.GetInstance<T>();
    }

    public void Register<TService,TImplementation>() where TService : class where TImplementation : class, TService
    {
        Container.Register<TService, TImplementation>();
    }

    private DefaultPort() {}
    public abstract IPort Initialize();
}