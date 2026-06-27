using System;

namespace Codeteam.Domain.Security
{
    public class UserAutorizationBuild
    {
        private readonly User user;
        private Context context;

        public UserAutorizationBuild(User user)
        {
            this.user = user;
        }

        public UserAutorizationBuild WithRole(string roleName)
        {
            this.user.Auth.Roles.Add(new Role(roleName,this.context));
            return this;
        }

        public User GetUser()
        {
            return user;
        }

        public UserAutorizationBuild WithContext(string contextName)
        {
            this.context=new Context(contextName);
            return this;
        }
    }
}
