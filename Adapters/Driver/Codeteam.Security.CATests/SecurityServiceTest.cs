using NUnit.Framework;
using Codeteam.Adapters;
using Codeteam.ApplicationPorts.Ports.Driven;
using Codeteam.Notify.Mail;
using Codeteam.Repository.EntityFramework;
using SimpleInjector;

namespace Codeteam.Security.CATests
{
    public class SecurityServiceTest
    {
        private IDomainPort domain;

        [SetUp]
        public void SetUp()
        {
            var container = new Container();
            domain = new AdapterBuilder(() => container)
                .With(new RepositoryPort(() => container),"repository")
                .With(new FakeMailPort(() => container),"mail")
                .Build().Domain;
        }

        [Test]
        public void CreateSecurityService()
        {
            Assert.That(domain.Security,Is.Not.Null);
            Assert.That(domain.Security.User,Is.Not.Null);
        }
    }
}
