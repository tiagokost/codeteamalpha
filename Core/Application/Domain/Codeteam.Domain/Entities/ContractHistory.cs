using Codeteam.Domain.Process;
using System;

namespace Codeteam.Domain.Entities
{
    public class ContractHistory : DomainObject
    {
        public virtual DateTime DateCreateHistory { get; set; }
        public virtual DateTime DateContractCancel { get; set; }
        public virtual string InfoHistory { get; set; }
        public virtual Tenant Tenant { get; set; }

        public virtual ContractState State { get; set; }
        public virtual Guid ContractId { get; set; }
    }
}