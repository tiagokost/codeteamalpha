using System.Collections.Generic;
using Codeteam.Domain.Security;

namespace Codeteam.Security.CA
{
    public static class UserAuthorizationMock
    {
        private static List<User> users;

        public static void Init()
        {
            users = new List<User>();
            User admin = new User("admin@email.com", "123456");
            var adminBuild = 
                new UserAutorizationBuild(admin)
                 .WithContext("TENANT")
                   .WithRole("TENANT_ADMIN");
            
            User manager = new User("manager@email.com", "123456");
            var managerBuild =
                new UserAutorizationBuild(manager)
                 .WithContext("TENANT")
                   .WithRole("TENANT_MANAGER");

            users.Add(adminBuild.GetUser());
            users.Add(managerBuild.GetUser());
        }

        public static ICollection<User> GetAll()
        {
            return users;
        }
    }
}
