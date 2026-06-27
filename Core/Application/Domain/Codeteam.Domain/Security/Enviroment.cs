using System.Collections.Generic;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class Enviroment : DomainObject
    {
        public ICollection<Role> Role { get; set; }
    }
}
