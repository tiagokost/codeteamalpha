using System;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class Context : DomainObject
    {
        public Context(string contextName)
        {
            this.Name = contextName;
        }

        public string Name { get; private set; }

        public override bool Equals(object obj)
        {
            return obj is Context context &&
                   Name == context.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name);
        }

        public static implicit operator string(Context c) => c.Name;
        public static explicit operator Context(string c) => new Context(c);
    }
}
