using Codeteam.Domain.Entities;
using NUnit.Framework;
using System.Linq;
using Moq;
using System.Collections.Generic;
using Codeteam.Domain.Ports.DriverPorts.Services.Impl;
using Codeteam.Domain.Repositories;

namespace Codeteam.ApplicationTests.Services
{
    public class OfferCatalogServiceTest
    {
        private Mock<OfferCatalogRepository> offerCatalogRepository;
        private OfferCatalogService offerCatalogService;

        [SetUp]
        public void Setup()
        {
            this.offerCatalogRepository = new Moq.Mock<OfferCatalogRepository>();
            this.offerCatalogService = new OfferCatalogService(offerCatalogRepository.Object);

        }
        [Test]
        public void shouldAnyOfferPort()
        {
            Assert.That(offerCatalogService,Is.Not.Null);
            Assert.That(offerCatalogService is OfferCatalogService, Is.True);
        }

        [Test]
        public void shouldListCatalogFromTenant()
        {
            offerCatalogRepository.Setup(x => x.SelectFromTenant(It.IsAny<Tenant>()))
                  .Returns(new List<OfferCatalog>() { 
                      new OfferCatalog("CAT. NAME") { Active = true }
                      ,new OfferCatalog("CAT. NAME 2") { Active = false }
                  });
            
            var tenant = new Tenant("OWNER");
            
            var catalog = offerCatalogService.GetActiveOfferCatalogFromTenant(tenant);
            Assert.That(catalog.Any(),Is.True);
            Assert.That(catalog.Count(),Is.EqualTo(1));
        }
    }
}
