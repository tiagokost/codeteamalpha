using System;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Entities
{
    public sealed class Voucher : DomainObject
    {
        public Voucher(DateTime dateOfIssue, DateTimeOffset hourOfIssue, Company company, Business business)
        {
            DateOfIssue = dateOfIssue.Date;
            HoursOfIssue = hourOfIssue;
            Company = company;
            Business = business;
            BusinessName = business?.Name;
        }

        public DateTime DateOfIssue { get; set; }
        public DateTimeOffset HoursOfIssue { get; set; }

        public Offer Offer { get; set; }

        public string OfferText { get; set; }

        public Company Company { get; set; }

        public Business Business { get; set; }

        public string BusinessName { get; set; }
        public int Value { get; internal set; }
        internal VoucherState State { get; set; }

        public override void Validate()
        {
            base.Validate();

            if (Business == null)
                throw new DomainException("Business can't be null.");

            if (Company == null)
                throw new DomainException("Company can't be null.");

            if (DateOfIssue.Hour > 0 || DateOfIssue.Minute>0 || DateOfIssue.Second>0 || DateOfIssue.Millisecond>0)
                throw new DomainException("Invalid DateOfIssue");

            if (Value == 0)
                throw new DomainException("Value can't be 0.");
        }

    }
}
