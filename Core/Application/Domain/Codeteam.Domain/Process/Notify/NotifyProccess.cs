using Codeteam.Domain.Process.Base;
using System.Diagnostics;

namespace Codeteam.Domain.Process.Notify
{
    public class NotifyProccess : DomainProcessImpl<DomainObject>, DomainProcess
    {
        public NotifyProccess(DomainObject domainObject) : base(domainObject)
        {
        }

        public NotifyProccess() : base(null)
        {
        }

        protected override void OnExecute()
        {
            base.OnExecute();

            Debug.WriteLine("Notified");
        }

    }
}
