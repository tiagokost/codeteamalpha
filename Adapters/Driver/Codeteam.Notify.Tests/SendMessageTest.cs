using Codeteam.Adapters;
using Codeteam.ApplicationPorts;
using Codeteam.Notify.Mail;
using Codeteam.Repository.InMemory;
using NUnit.Framework;
using SimpleInjector;

namespace Codeteam.Notify.Test
{
    public class Tests
    {
        private Application application;

        [SetUp]
        public void Setup()
        {
            var container = new Container();
            this.application = new AdapterBuilder(() => container)
               .With( new FakeMailPort(() => container), "mail")
               .With( new RepInMemoryPort(() => container), "repository")
               .Build();
        }

        [Test]
        public void GetMailInstance()
        {
            var notifier = this.application.Domain.Message;

            notifier?.SendMail("sender", "recipient", "title", "<br>");

            Assert.That(notifier, Is.Not.Null);
        }
    }
}