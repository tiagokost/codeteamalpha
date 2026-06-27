using Codeteam.Domain.Services.Base;
using System;
using System.Collections.Generic;

namespace Codeteam.Domain.Exceptions
{
    public class DomainException : Exception
    {
        private readonly ICollection<ValidationMessage> validationMessage;

        public DomainException()
            :base("DomainException")
        {

        }
        public DomainException(string message) : base(message)
        {
        }

        public DomainException(string message, System.Collections.Generic.ICollection<Services.Base.ValidationMessage> validationMessages) : base(message)
        {
            this.validationMessage = validationMessages;
        }
    }
}
