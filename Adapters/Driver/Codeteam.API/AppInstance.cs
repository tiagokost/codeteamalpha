using Codeteam.Adapters;
using Codeteam.ApplicationPorts;
using Codeteam.Notify.Mail;
using Codeteam.Repository.EntityFramework;
using SimpleInjector;

namespace Codeteam.API
{
    public static class AppInstance
    {
        private static Application application;
        public static void Init(string connectionString)
        {
            var container = () => new Container();
            application = new AdapterBuilder(container)
                .With(new FakeMailPort(container),"mail")
                .With(new RepositoryPort(container), "repository")
                .Build();
        }

        internal static Application Current
        {
            get
            {
                if (application == null)
                {
                    Init(null); return application;
                }
                else return application;
            }

        }
    }
}
