using System;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using Codeteam.Domain.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Codeteam.Domain.Entities
{
    public class Tenant : DomainObject
    {
        protected Tenant()
        {

        }
        public Tenant(string name)
        {
            this.Name = name;
            this.TenantId = Guid.NewGuid();
        }

        public virtual Guid TenantId { get; set; }
        public virtual string Name { get; set; }
        public virtual string Document { get; set; }
        public virtual string ContactPhone { get; set; }
        public virtual string ContactName { get; set; }

        public virtual ICollection<ContractHistory> History { get; set; }
        public virtual ContractHistory Contract
        {
            get
            {
                return History.OrderBy(x => x.DateCreateHistory).Last();
            }
        }

        public override void Validate()
        {
            if (Name == null)
                throw new EntityValidateException("Tenant name is null.");
            if (Document == null)
                throw new EntityValidateException("Tenant document is null.");
            if (Document.ToString().Length != 14)
                throw new EntityValidateException("Invalid document.");
            if (!Document.OnlyNumber())
                throw new EntityValidateException("Expected only numbers from Document. ");

            base.Validate();
        }

        public static implicit operator Tenant(string obj) => new Tenant(obj);
        public static explicit operator string(Tenant obj) => obj?.Name;

        //public override bool Equals(object obj)
        //{
        //    if (obj is string && Name != null)
        //        return Name.Equals((string)obj);
        //    return base.Equals(obj);
        //}

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return base.ToString();
        }

        public override bool Equals(object obj)
        {
            return obj is Tenant tenant &&
                   TenantId.Equals(tenant.TenantId) &&
                   Name == tenant.Name;
        }
    }
}
