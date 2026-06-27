using Codeteam.Domain.Entities;
using NUnit.Framework;

namespace Codeteam.Repository.IntegrationTests
{
    public class OfferCatalogRepositoryTest : BaseTest
    {
        private Tenant tenant;

        [Test]
        public void shouldInsertOfferCatalog()
        {
            this.tenant = MockTenant();
            Assert.DoesNotThrow(() => _session.Save(MockOfferCatalog(tenant)));
            Assert.DoesNotThrow(() => _session.Save(MockOfferCatalog(tenant)));
            _session.Flush();
        }

        [TearDown]
        public void Dispose()
        {
            var offerCatalogs = _session.Query<OfferCatalog>();
            foreach (var item in offerCatalogs)
            {
                _session.Delete(item);
            }

            _session.Delete(this.tenant);

            _session.Flush();
        }
    }
}
