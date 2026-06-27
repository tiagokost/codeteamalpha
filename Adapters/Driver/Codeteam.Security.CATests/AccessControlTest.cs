using NUnit.Framework;
using Codeteam.Adapters;
using Codeteam.ApplicationPorts.Ports.Driven;
using Codeteam.Domain.Security;
using Codeteam.Notify.Mail;
using Codeteam.Repository.EntityFramework;
using SimpleInjector;

namespace Codeteam.Security.CATests
{
    public class AccessControlTest
    {
        private IDomainPort domain;

        [SetUp]
        public void Setup()
        {
            var container = new Container();
            domain = new AdapterBuilder(() => container)
                .With(new RepositoryPort(() => container),"repository")
                .With(new FakeMailPort(() => container),"mail")
                .Build().Domain;
        }

        [Test]
        public void Logon()
        {
            User user = new User("admin@email.com","123456");
            UserAuth userAuth = new(user, this.domain.Security.AccessControl);
            userAuth.Execute();
            Assert.That(userAuth.Result,Is.True);
        }
    }
}