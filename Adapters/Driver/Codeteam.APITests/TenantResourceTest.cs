using Codeteam.API;
using Codeteam.API.Dto;
using Codeteam.API.Resources;
using Codeteam.API.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;

namespace Codeteam.APITests
{

    public class TenantResourceTest
    {
        private Mock<ILogger<TenantDto>> loggerMock;

        [SetUp]
        public void Setup()
        {
            AppInstance.Init(Config.CONN);
            this.loggerMock = new Mock<ILogger<TenantDto>>();

        }
        [Test]
        public void RegisterTenant_PostActionResult()
        {
            var tenantDto = new TenantDto();
            tenantDto.TenantId = Guid.NewGuid();
            tenantDto.Name = "Jhon Silva";
            tenantDto.Document = "32097144000102";

            var resource = new TenantResource(loggerMock.Object);

            ActionResult actionResult = resource.Post(tenantDto);

            Assert.That(typeof(OkResult), Is.EqualTo( actionResult.GetType()));
        }

        [Test]
        public void RegisterTenant_ResponseError()
        {
            var tenantDto = new TenantDto();
            tenantDto.Name = null;
            tenantDto.Document = "32097144000102";

            var resource = new TenantResource(loggerMock.Object);

            var ex = Assert.Throws<ErrorException>(()=> resource.Post(tenantDto));
            Assert.That(ex.Errors.First().Message, Is.EqualTo("Tenant name is null."));
        }
    }
}
