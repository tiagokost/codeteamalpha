using System.Collections.Generic;
using Codeteam.Domain.Services.Base;

namespace Codeteam.Domain.Services
{
    public class BaseService
    {
        ICollection<ValidationMessage> _validationMessages;
        public ICollection<ValidationMessage> ValidationResult { get { return _validationMessages; }  set { _validationMessages = value; } }
    }
}
