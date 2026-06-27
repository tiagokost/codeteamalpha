using Codeteam.Domain.Entities;
using Codeteam.Repository.NHibernate;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NHibernate;
using System.Threading.Tasks;

namespace Codeteam.Repository.IntegrationTests
{
    public static class Setup
    {
        internal static string CONN = "Data Source=ALPHADB_B.db;Version=3;New=True;";
        internal static async Task InstallAsync()
            
            Session.Provider = serviceScope;
        }
    }
}




