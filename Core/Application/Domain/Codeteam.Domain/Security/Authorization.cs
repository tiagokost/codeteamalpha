using System.Collections.Generic;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class Authorization : DomainObject
    {
        private readonly ICollection<Role> roles;

        public Authorization()
        {
            roles = new List<Role>();
        }
        public ICollection<Role> Roles { get => roles; }
    }
}
