using NUnit.Framework;
using System.Threading.Tasks;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Security;
using System;
using Codeteam.Domain.Services;

namespace Codeteam.ApplicationTests
{
    public class UserServiceTest : BaseTest
    {
        private IUserService userService;

        [SetUp]
        public void Setup()
        {
            this.userService = application.Domain.Security.User;       
        }

        [Test]
        public void ListUserProfileOnNullUser()
        {
            Assert.Throws<DomainException>(()=>userService.UserProfile(null));
        }
        [Test]
        public void NewUser_EmailAndPhoneAndName()
        {
            User user = new("email@email.com","21999282828","USER NAME");
            Assert.That("USER NAME", Is.EqualTo( user.Name));
            Assert.That("21999282828", Is.EqualTo( user.Phone));
            Assert.That("email@email.com", Is.EqualTo( user.Email));
        }

        [Test]
        public async Task NewUserRegister_EmailAndPhoneAndName()
        {
            User user = new("email@email.com", "21999282828", "USER NAME");
            user.Password = "12345677";
            userService.RegisterNewUser(user);
            User userRegistered = await Task.Run(()=> userService.GetUserByIdentity(user));
            Assert.That(user,Is.EqualTo( userRegistered));
        }

        [Test]
        public async Task NewUserRegisterPartial_EmailAndPhoneAndName()
        {
            var mailRandom = Guid.NewGuid();
            User user = new(mailRandom + "@email.com", "21999282828", mailRandom.ToString());
            user.Password = "2020333";
            userService.RegisterNewUser(user);
            User userRegistred = await Task.Run(() => userService.GetUserByIdentity(user));
            Assert.That(false, Is.EqualTo(userRegistred.Active));
        }


        [Test]
        public void CreateUserWithAuth()
        {
            User user = new("email@email.com", "21999282828", "USER NAME");
            Assert.That(user.Auth,Is.Not.Null);

            User user2 = new("email@email.com", "21999282828");
            Assert.That(user2.Auth,Is.Not.Null);
        }

        [Test]
        public void CreateUserWithRoles()
        {
            User user = new("email@email.com", "21999282828", "USER NAME");
            Assert.That(user.Auth.Roles,Is.Not.Null);
            User user2 = new("email@email.com","12388889");
            Assert.That(user2.Auth.Roles,Is.Not.Null);
        }


        [Test]
        public void CompairUserFromEquals()
        {
            User user = new("email@email.com", "21999282828", "USER NAME");
            User userDuplicated = new("email@email.com", "21999282828", "USER NAME 2");

            Assert.That(user,Is.EqualTo( userDuplicated));

            user = new("email@email.com", "21999282822", "USER NAME");
            userDuplicated = new("email@email.com", "21999282828", "USER NAME 2");

            Assert.That(user,Is.EqualTo( userDuplicated));

            user = new("email@email.com", "21999282822", "USER NAME");
            userDuplicated = new("email@emaiu.com", "21999282828", "USER NAME");

            Assert.That(user,Is.Not.EqualTo( userDuplicated));
        }
    }
}