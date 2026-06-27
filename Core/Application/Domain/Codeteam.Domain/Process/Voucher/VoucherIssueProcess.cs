using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process.Base;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Codeteam.ApplicationTests")]
namespace Codeteam.Domain.Process
{
    internal sealed class VoucherIssueProcess : DomainProcessImpl<Voucher>
    {
        public VoucherIssueProcess(Voucher domainObject) 
            : base(domainObject)
        {
        }

        protected override void OnExecute()
        {
            Voucher voucher = (Voucher)domainObject;
            try
            {
                voucher.Validate();
            }
            catch (DomainException)
            {
                throw;
            }
        }

        protected override void OnRollBack()
        {
            ((Voucher)this.domainObject).State = VoucherState.Pending; 
        }

    }
}
