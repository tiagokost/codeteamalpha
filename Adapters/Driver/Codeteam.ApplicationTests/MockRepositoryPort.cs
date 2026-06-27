using System;
using Codeteam.ApplicationPorts.Ports;
using Codeteam.Domain.Repositories;
using Moq;
using SimpleInjector;

namespace Codeteam.ApplicationTests
{
    public class MockRepositoryPort : DefaultPort, IDrivenPort
    {
        public MockRepositoryPort(Func<Container> container) : base(container)
        {
        }

        public override IPort Initialize()
        {
            Container.RegisterInstance(new Mock<CompanyRepository>().Object);
            return this;
        }
    }
}
