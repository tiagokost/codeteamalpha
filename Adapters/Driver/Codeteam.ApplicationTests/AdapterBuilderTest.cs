using Codeteam.Adapters;
using Codeteam.Notify.Mail;
using NUnit.Framework;
using System;
using SimpleInjector;

namespace Codeteam.ApplicationTests
{
    public class AdapterBuilderTest
    {
        [Test]
        public void NotRepeatPortType()
        {
            var container = new Container();
            var appBuilder = new AdapterBuilder(() => container);
            Assert.Throws<Exception>(() => appBuilder
            .With(new FakeMailPort(() => container), "mail")
            .With(new FakeMailPort(() => container),"mail1ı"));
        }
    }
}
