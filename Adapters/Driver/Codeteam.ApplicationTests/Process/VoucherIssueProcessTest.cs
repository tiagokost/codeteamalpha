using NUnit.Framework;
using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using Codeteam.Domain.Process.Notify;

namespace Codeteam.ApplicationTests.Process
{
    public class VoucherIssueProcessTest : BaseTest
    {
        DateTime dateOfIssue;
        Company company;
        Business business;
        Voucher voucher;

        [Test]
        public void CreateVoucherObject()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);

            Assert.That(dateOfIssue.Date, Is.EqualTo(voucher.DateOfIssue));
            Assert.That(company, Is.EqualTo(voucher.Company));
            Assert.That(business.Name, Is.EqualTo(voucher.BusinessName));
            Assert.That(business, Is.EqualTo(voucher.Business));
        }

        private void buildVoucher(out DateTime dateOfIssue, out Company company, out Business business, out Voucher voucher)
        {
            dateOfIssue = DateTime.Now;
            company = new Company("Company Name");
            business = new Business();
            voucher = new Voucher(dateOfIssue, dateOfIssue, company, business);
        }

        [Test]
        public void CreateVoucherIssueProcessObject()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);

            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            Assert.That(voucherIssueProcess,Is.Not.Null);
        }

        [Test]
        public void CreateVoucherIssueProcess_CompanyNull()
        {
            buildVoucher(out dateOfIssue,out company, out business, out voucher);
            voucher.Company = null;
            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            Assert.Throws<DomainException>(() => voucherIssueProcess.Execute());
        }

        [Test]
        public void CreateVoucherIssueProcess_BusinessNull()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);
            voucher.Business = null;
            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            Assert.Throws<DomainException>(() => voucherIssueProcess.Execute());
        }
        [Test]
        public void CreateVoucherIssueProcess_DateNotContainsHour()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);
            voucher = new Voucher(dateOfIssue, dateOfIssue, company, business);
            Assert.That(voucher.DateOfIssue.Hour, Is.EqualTo(0));
            Assert.That(voucher.DateOfIssue.Minute, Is.EqualTo(0));
            Assert.That(voucher.DateOfIssue.Second, Is.EqualTo(0));
            Assert.That(voucher.DateOfIssue.Millisecond, Is.EqualTo(0));
        }
        [Test]
        public void CreateVoucherIssueProcess_ThrowExceptionWhenDateContainsHour()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);

            Assert.That(voucher.DateOfIssue.Date,Is.EqualTo(DateTime.Now.Date));

            voucher.DateOfIssue = DateTime.Now;

            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            Assert.Throws<DomainException>(() => voucherIssueProcess.Execute());
        }

        [Test]
        public void CreateVoucherIssueProcess_SetPendingOnRollBack()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);
            voucher.Business = null;
            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            try
            {
                voucherIssueProcess.Execute();
            }
            catch (DomainException)
            {
                Assert.That(VoucherState.Pending, Is.EqualTo(this.voucher.State));
            }

        }

        [Test]
        public void CreateVoucherIssueProcess_ThrowOnValueZero()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);
            voucher.Value = 0;
            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);

            Assert.Throws<DomainException>(() => voucherIssueProcess.Execute());

        }


        [Test]
        public void SendMailOnSuccess()
        {
            buildVoucher(out dateOfIssue, out company, out business, out voucher);
            voucher.Value = 1000;

            var process = new DomainProcessFlow<Voucher>();

            var voucherIssueProcess = new VoucherIssueProcess(this.voucher);
            var sendMail = new NotifyProccess();

            process.RegisterProcess(voucherIssueProcess)
                .OnSuccess(sendMail);

            process.Execute();
            Assert.Pass("Passed");

        }
    }
}
