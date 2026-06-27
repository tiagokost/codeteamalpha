using NUnit.Framework;
using Codeteam.Adapters;
using Codeteam.Repository.InMemory;
using Codeteam.Notify.Mail;

namespace Codeteam.ApplicationTests.Services
{
    public class ApplicationContainerTest
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void BuildApplicationContainer()
        {
            var container = new AdapterBuilder()
                .With(new RepInMemoryPort())
                .With(new FakeMailPort())
                .Build();

            Assert.That(container,Is.Not.Null);
        }
    }
}
