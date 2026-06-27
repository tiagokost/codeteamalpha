using Codeteam.Domain.Process;

namespace Codeteam.Domain.Entities
{
    public class CompanyAssociationType : DomainObject
    {
        public CompanyAssociationType(string description)
        {
            Description = description;
        }

        public CompanyAssociationType()
        {

        }

        public virtual string Description { get; set; }

        public override string ToString()
        {
            return Description;
        }

        public static implicit operator CompanyAssociationType(string str) => new CompanyAssociationType(str);
        public static explicit operator string(CompanyAssociationType obj) => obj.Description;
    }
}
