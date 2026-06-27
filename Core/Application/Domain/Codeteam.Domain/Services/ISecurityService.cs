using Codeteam.Domain.Integration;
using Codeteam.Domain.Security;

namespace Codeteam.Domain.Services
{
    public interface ISecurityService
    {
        public IAccessControl AccessControl { get;  }
        public IMessageService MessageService { get; }
        public IUserService User { get; }

    }
}
