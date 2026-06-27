using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Codeteam.Domain.Entities
{
    public class OfferCatalog : DomainObject
    {
        public OfferCatalog() { }

        public OfferCatalog(string catalogName)
        {
            this.CatalogName = catalogName;
            this.Offers = new List<Offer>();
            this.OfferCatalogId = Guid.NewGuid();
        }
        public virtual Guid OfferCatalogId { get; set; }
        public virtual ICollection<Offer> Offers { get; set; }
        public virtual string CatalogName { get; set; }
        public virtual Tenant Tenant { get; set; }


        public virtual void AddOffer(Offer offer)
        {
            ValidTenant(offer);

            if (Any(offer))
                throw new EntityValidateException("Offer already exists in the catalog.");
            if (Tenant == null)
                Tenant = offer.Tenant;
            this.Offers.Add(offer);
        }

        private void ValidTenant(Offer offer)
        {
            var tenant = offer.Tenant;
            if (Offers.Count > 0 && !Offers.Any(x => x.Tenant.Equals(tenant)))
            {
                throw new EntityValidateException("There can'not be more than one tenant offer.");
            }
        }

        private bool Any(Offer offer)
        {
            return this.Offers.Any(x => x.Equals(offer));
        }

        public override bool Equals(object obj)
        {
            return obj is OfferCatalog catalog &&
                   EqualityComparer<Tenant>.Default.Equals(Tenant, catalog.Tenant) &&
                   Active == catalog.Active &&
                   AlterDate == catalog.AlterDate &&
                   EqualityComparer<ICollection<Offer>>.Default.Equals(Offers, catalog.Offers) &&
                   CatalogName == catalog.CatalogName;
        }


    }
}
