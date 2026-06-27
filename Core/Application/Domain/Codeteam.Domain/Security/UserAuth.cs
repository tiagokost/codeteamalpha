using System;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Integration;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Security
{
    public class UserAuth : DomainProcessImpl<User>
    {
        private readonly IAccessControl accessControl;
        private readonly IMessageService mail;

        public bool Result { get; private set; }

        public UserAuth(DomainObject domainObject, IAccessControl accessControl) :
            base(domainObject)
        {
            this.accessControl = accessControl ?? throw new ArgumentException();
        }
        public UserAuth(DomainObject domainObject, IAccessControl accessControl,IMessageService mail) :
            this(domainObject,accessControl)
        {
            this.mail = mail;
        }

        private bool Logon(User user)
        {
            if (user == null)
                throw new DomainException("User not is null.");

            var result = accessControl.Logon(user);
            if(result != null)
            {
                if (result.Authenticated)
                {
                    return true;
                }
            }
            
            return false;
        }

        protected override void OnExecute()
        {
            this.Result = Logon(this.domainObject as User);
            if (this.Result)
                mail?.SendMail("sender", "recipient", "title", "<br>");
        }
    }
}
