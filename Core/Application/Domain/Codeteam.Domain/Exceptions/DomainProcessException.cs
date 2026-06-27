using Codeteam.Domain.Services.Base;
using System.Collections.Generic;

namespace Codeteam.Domain.Exceptions
{
    public class DomainProcessException : DomainException
    {
        public DomainProcessException()
        {
        }

        public DomainProcessException(string message) : base(message)
        {
        }

        public DomainProcessException(string message, ICollection<ValidationMessage> validationMessages) : base(message, validationMessages)
        {
        }
    }
}
