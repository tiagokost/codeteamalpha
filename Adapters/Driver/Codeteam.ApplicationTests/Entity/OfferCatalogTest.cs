using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using NUnit.Framework;
using System.Linq;

namespace Codeteam.ApplicationTests.Entity
{
    public class OfferCatalogTest
    {
        private const string CATALOG_NAME = "Catalog Test";
        private const string PRODUCT_10_OFF = "Product 10% off";
        private const int INVALID_PERC_DISCOUNT = 0;
        private const string TENANT_DEFAULT = "OWNER";

        [Test]
        public void shouldCreateOfferCatalog()
        {
            OfferCatalog catalog = buildDefaultCatalog();

            Assert.That(CATALOG_NAME,Is.EqualTo( catalog.CatalogName));
            Assert.That(catalog.Offers.Any(x => (string)x.Product == PRODUCT_10_OFF),Is.True);
            Assert.That(catalog.Offers.Any(x => x.PriceOffer == 90),Is.True);
            Assert.That(catalog.Offers.Any(x => x.PriceOriginal == 100),Is.True);
            Assert.That(catalog.Offers.Any(x => x.DiscountPercent == 10),Is.True);
        }

        private static OfferCatalog buildDefaultCatalog()
        {
            var catalog = new OfferCatalog(CATALOG_NAME);
            catalog.AddOffer(new Offer(
                    product: new Product(PRODUCT_10_OFF,null, TENANT_DEFAULT)
                    , priceOriginal: 100
                    , priceOffer: 90
                    , discountPercent: 10));
            return catalog;
        }

        [Test]
        public void offerShouldBeDiscountPercent()
        {
            Assert.Throws<EntityValidateException>(() =>
            {

                var offer = new Offer(new Product(PRODUCT_10_OFF,null, TENANT_DEFAULT)
                    , 100
                    , 100
                    , INVALID_PERC_DISCOUNT);
            },"Discount is required into offer.");

            Assert.DoesNotThrow(() =>
            {
                var offer = new Offer(new Product(PRODUCT_10_OFF, null, TENANT_DEFAULT)
                    , 100
                    , 80
                    , 20);
            });
        }

        [Test]
        public void shouldThrowsOnOfferExist()
        {
            Assert.Throws<EntityValidateException>(() => {
                var catalog = new OfferCatalog(CATALOG_NAME);
                catalog.AddOffer(newOffer());
                catalog.AddOffer(newOffer());

                static Offer newOffer()
                {
                    return new Offer(
                                        product: PRODUCT_10_OFF
                                        , priceOriginal: 100
                                        , priceOffer: 90
                                        , discountPercent: 10);
                }
            }, "Offer already exists in the catalog.");
        }

        [Test]
        public void thereCannotBeMoreThanOneTenantOffer()
        {
            Assert.Throws<EntityValidateException>(() =>
            {
                var catalog = buildDefaultCatalog();
                
                var productOtherTenant = new Product(PRODUCT_10_OFF, null, "OTHER");
                
                var offerOtherTenant = new Offer(productOtherTenant, 0, 0, 0);

            }, "There can'not be more than one tenant offer.");
        }
    }
}
