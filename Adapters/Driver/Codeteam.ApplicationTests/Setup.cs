using Codeteam.Repository.NHibernate;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;

namespace Codeteam.ApplicationTests
{
    public static class Setup
    {
        public static string CONN = "Data Source=ALPHADB.db;Version=3;New=True;";
        internal static async Task InstallAsync()
        {
            using IHost host = Host.CreateDefaultBuilder()
            .ConfigureServices((_, services) =>
                services
                    .AddNHibernate(CONN)
                    )
            .Build();
            using IServiceScope serviceScope = host.Services.CreateScope();
            
            Session.Provider = serviceScope;

            await host.RunAsync();

        }

    }
}




