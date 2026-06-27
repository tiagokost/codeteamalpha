using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using NUnit.Framework;

namespace Codeteam.ApplicationTests.Entity
{

    public class ProductTest
    {
        [Test]
        public void createProduct()
        {
            var product = new Product("Product Name","Product Test","OWNER" )
            {
                Active = true,
                AlterDate = System.DateTime.Now
            };

            Assert.That(product.Name,Is.EqualTo("Product Name"));
            Assert.That( product.Description, Is.EqualTo("Product Test"));
            Assert.That( product.Active, Is.True);
            Assert.That((string)product.Tenant, Is.EqualTo("OWNER"));
        }

        [Test]
        public void expectedExceptionIfTenantNull()
        {
            Assert.Throws<EntityValidateException>(() =>
            {
                new Product("Product Name", "Product Test", null);
            },"Tenant is required.");  
        }
    }
}
