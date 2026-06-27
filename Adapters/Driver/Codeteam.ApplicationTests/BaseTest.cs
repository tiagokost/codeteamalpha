using Codeteam.Adapters;
using Codeteam.ApplicationPorts;
using Codeteam.ApplicationPorts.Ports.Driven;
using Codeteam.Notify.Mail;
using Codeteam.Repository.EntityFramework;
using NUnit.Framework;
using SimpleInjector;

namespace Codeteam.ApplicationTests
{
    public class BaseTest
    {
        protected Application application;
        [SetUp]
        protected void SetUp()
        {
            var container = new Container();
            var containerFactory = () => container;
            application = new AdapterBuilder(containerFactory)
                .With(new RepositoryPort(containerFactory), "repository")
                .With(new FakeMailPort(containerFactory), "mail")
                .With(new SecurityPort(containerFactory),"security")
                .Build();
        }
    }
}
