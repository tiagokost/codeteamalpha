using Codeteam.Domain.Process;

namespace Codeteam.Domain.Entities
{
    public class CompanyAddress : DomainObject
    {
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Street { get; set; }
        public string AddressComplement { get; set; }
    }
}