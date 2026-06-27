using System;
using System.Security;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class User : DomainObject
    {
        private readonly Authorization auth;
        public virtual string Login { get; set; }
        public virtual string Email { get; set; }
        public virtual string Password { get; set; }
        public virtual string Phone { get; set; }
        public virtual string Name { get; set; }
        public virtual Authorization Auth { get => auth;  }

        public User()
        {
            auth = new Authorization();
        }

        public User(string email, string phone, string name)
            :this()
        {
            Email = email;
            Name = name;
            Phone = phone;
            Login = email;
            Active = false;
        }

        public User(string email, string password)
            :this()
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new SecurityException("A user must have e-mail and password");
            Email = email;
            Login = email;
            Password = password;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is User)) return false;
            var emailAreEquals = (obj as User).Email == Email;
            var phoneAreEquals = (obj as User).Phone == Phone;
            return emailAreEquals || phoneAreEquals;
        }

        public override int GetHashCode()
        {
            return Convert.ToInt32(Phone);
        }
    }
}
