using System.Collections.Generic;
using Codeteam.Domain.Services.Base;

namespace Codeteam.ApplicationPorts.Ports;

public interface IDriverPort : IPort
{
    ICollection<ValidationMessage> ValidationResult { get; set; }
    T GetInstance<T>() where T : class;
}