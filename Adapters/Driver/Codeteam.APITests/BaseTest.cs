using Codeteam.Adapters;
using Codeteam.ApplicationPorts;
using Codeteam.Notify.Mail;
using Codeteam.Repository.EntityFramework;
using NUnit.Framework;
using SimpleInjector;

namespace Codeteam.APITests;

internal class BaseTest
{
    protected Application application;
    [SetUp]
    internal void Init()
    {
        var container = new Container();
        this.application = new AdapterBuilder(() => container)
            .With(new FakeMailPort(() => container), "mail")
            .With(new RepositoryPort(() => container), "repository")
            .Build();
    }
}