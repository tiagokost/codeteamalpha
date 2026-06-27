using NUnit.Framework;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Exceptions;
using Codeteam.Domain.Services;

namespace Codeteam.ApplicationTests.Services
{
    public class TenantServiceTest : BaseTest
    {
        private ITenantService tenantService;
        [SetUp]
        public void Setup()
        {
            this.tenantService = application.Domain.Tenant;
        }

        [Test]
        public void CreateTenantService()
        {
            Assert.That(tenantService,Is.Not.Null);
        }

        [Test]
        public void InsertNewTenant()
        {
            Tenant tenant = new("Any");
            tenant.TenantId = System.Guid.NewGuid();
            tenant.Document = "00000000000000";
            tenant.ContactName = "Jhonny Bon Jovi";
            tenant.ContactPhone = "+5529888666666";

            tenantService.RegisterNewTenant(tenant);
            var tenantResult = tenantService.GetAsync(tenant).Result;
            Assert.That(tenantResult.Name, Is.EqualTo( tenant.Name));
            Assert.That(tenantResult.TenantId, Is.EqualTo(tenant.TenantId));
            Assert.That(tenantResult.Document, Is.EqualTo( tenant.Document));
            Assert.That(tenantResult.ContactName, Is.EqualTo( tenant.ContactName));
            Assert.That(tenantResult.ContactPhone, Is.EqualTo( tenant.ContactPhone));

        }

        [Test]
        public void ValidateNameAndDocumentOnNewTenant()
        {
            Tenant tenant = new(null);
            tenant.TenantId = System.Guid.NewGuid();
            tenant.Name = null;
            tenant.Document = null;

            Assert.Throws<EntityValidateException>(() => tenantService.RegisterNewTenant(tenant));
            tenant.Name = "Any Name";
            Assert.Throws<EntityValidateException>(() => tenantService.RegisterNewTenant(tenant));
        }

        [Test]
        public void ValidateDocumento14CharFromTenant()
        {
            Tenant tenant = new("Name");
            tenant.TenantId = System.Guid.NewGuid();
            tenant.Document = "293";

            Assert.Throws<EntityValidateException>(() => tenantService.RegisterNewTenant(tenant));
            
            tenant.Document = "Anyqqqqqqqqqq";
            Assert.Throws<EntityValidateException>(() => tenantService.RegisterNewTenant(tenant));
            
            tenant.Document = "0029292929292";
            Assert.Throws<EntityValidateException>(() => tenantService.RegisterNewTenant(tenant));
            
        }

    }
}
