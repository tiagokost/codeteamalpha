using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Codeteam.Domain.Security;

namespace Codeteam.Security.CATests
{
    public class UserTests
    {
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void DoNotCreateUserWithoutEmailAndPassword()
        {
            Assert.Throws<SecurityException>(() => new User(null,null) );
        }

        [Test]
        public void UserBuild_Autorizations()
        {
            var user = new User("user@email.com", "123456");
            var build = new UserAutorizationBuild(user);
            build
                .WithRole("TENANT_ADMIN")
                .WithRole("MEMBERSHIP");
            user = build.GetUser();
            if(!user.Auth.Roles.Any(x=>x.Alias=="TENANT_ADMIN") || !user.Auth.Roles.Any(x => x.Alias == "MEMBERSHIP"))
              Assert.Fail();
            else Assert.Pass();
        }

        [Test]
        public void UserBuild_ContextAutorizations()
        {
            var user = new User("user@email.com", "123456");
            var build = new UserAutorizationBuild(user);
            build
                .WithContext("SYS_TENANT")
                    .WithRole("TENANT_ADMIN")
                    .WithRole("MEMBERSHIP")
                 .WithContext("APP_Codeteam")
                    .WithRole("APP_USER");
            user = build.GetUser();
            if (!user.Auth.Roles.Any(x => x.Alias == "TENANT_ADMIN" && x.Context == "SYS_TENANT") 
                || !user.Auth.Roles.Any(x => x.Alias == "MEMBERSHIP" && x.Context == "SYS_TENANT")
                || !user.Auth.Roles.Any(x => x.Alias == "APP_USER" && x.Context == "APP_Codeteam"))
                Assert.Fail();
            else Assert.Pass();
        }
    }
}
