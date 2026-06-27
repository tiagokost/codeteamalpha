using Codeteam.Domain.Services.Base;
using System;
using System.Collections.Generic;

namespace Codeteam.Domain.Process
{
    public class DomainObject
    {
        private ICollection<ValidationMessage> messages;

        public virtual void Validate()
        {
        }
        public virtual void Validate(ICollection<ValidationMessage> messages)
        {
            this.messages = messages;
        }

        public virtual ICollection<ValidationMessage> GetValidation()
        {
            return messages;
        }
        public Guid Id { get; set; }
        public virtual bool Active { get; set; }
        public virtual DateTime AlterDate { get; set; }

    }
}
