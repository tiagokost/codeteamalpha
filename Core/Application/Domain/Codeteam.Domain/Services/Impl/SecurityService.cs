using Codeteam.Domain.Integration;
using Codeteam.Domain.Security;

namespace Codeteam.Domain.Services
{
    public sealed class SecurityService : BaseService, ISecurityService
    {
        private readonly IAccessControl _accessControl;
        private readonly IUserService userService;
        private IMessageService messageService;

        public IAccessControl AccessControl { get => _accessControl; }

        public SecurityService(Domain.Services.IUserService userService, IAccessControl accessControl,IMessageService messageService)
        {
            this._accessControl = accessControl;
            this.userService = userService;
            this.messageService = messageService;

        }
        public IUserService User { get => userService; }

        public IMessageService MessageService { get => messageService; }
    }
}
