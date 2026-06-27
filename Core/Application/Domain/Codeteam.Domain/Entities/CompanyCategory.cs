using Codeteam.Domain.Process;

namespace Codeteam.Domain.Entities
{
    public class CompanyCategory : DomainObject
    {
        public CompanyCategory()
        {

        }
        public CompanyCategory(string name)
        {
            this.Name = name;

        }
        public virtual string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }

        public static implicit operator CompanyCategory(string str) => new CompanyCategory(str);
        public static explicit operator string(CompanyCategory obj) => obj.Name;

    }
}
