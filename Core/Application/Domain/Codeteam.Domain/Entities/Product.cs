using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Entities
{
    public class Product : DomainObject
    {
        public Product(string name, string description, Tenant tenant)
        {
            Name = name;
            Description = description;
            Tenant = tenant;
            if (tenant == null)
                throw new EntityValidateException("Tenant is required.");
        }

        public string Name { get; private set; }
        public string Description { get; private set; }
        public Tenant Tenant { get; private set; }

        public static implicit operator Product(string obj) => new Product(obj,null,null);
        public static explicit operator string(Product obj) => obj?.Name;

        public override bool Equals(object obj)
        {
            if (obj is string && Name != null)
                return Name.Equals((string)obj);

            if(obj is Product && Name != null)
            {
                return Name.Equals(((Product)obj).Name);
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
