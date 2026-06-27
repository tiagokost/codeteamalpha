using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class Role : DomainObject
    {
        public Role(string alias,Context context)
        {
            this.Alias = alias;
            this.context = context;
        }

        public string Alias { get; set; }
        public Context Context { get { return context; } }
        private readonly Context context;
    }
}
