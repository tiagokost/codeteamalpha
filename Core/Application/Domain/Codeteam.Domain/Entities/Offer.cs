using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Process;
using System.Collections.Generic;

namespace Codeteam.Domain.Entities
{
    public class Offer : DomainObject
    {
        private Offer()
        {

        }

        public Offer(Product product, decimal priceOriginal, decimal priceOffer, decimal discountPercent)
        {
            this.Product = product;
            this.PriceOffer = priceOffer;
            this.PriceOriginal = priceOriginal;
            this.DiscountPercent = discountPercent;
            this.Tenant = product?.Tenant;
            Validate();
        }
        
        public Product Product { get; private set; }
        public Tenant Tenant { get; private set; }
        public decimal PriceOriginal { get; private set; }
        public decimal PriceOffer { get; private set; }
        public decimal DiscountPercent { get; private set; }

        public override bool Equals(object obj)
        {
            return obj is Offer offer &&
                   EqualityComparer<Product>.Default.Equals(Product, offer.Product) &&
                   PriceOriginal == offer.PriceOriginal &&
                   PriceOffer == offer.PriceOffer &&
                   DiscountPercent == offer.DiscountPercent;
        }

        public override void Validate()
        {
            if (DiscountPercent <= 0)
            {
                throw new EntityValidateException("Discount is required.");
            }
            base.Validate();
        }
    }
}