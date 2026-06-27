using Codeteam.Domain.Services.Base;
using System.Collections.Generic;

namespace Codeteam.Domain.Ports.DriverPorts
{
    public interface DriverPort : Port
    {
        ICollection<ValidationMessage> ValidationResult { get; set; }
        T GetInstance<T>() where T : class;
    }
}
