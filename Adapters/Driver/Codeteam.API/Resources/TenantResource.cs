using Codeteam.API.Dto;
using Codeteam.API.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;

namespace Codeteam.API.Resources
{
    [ApiController]
    [Route("tenant")]
    public class TenantResource : ResourceBase<TenantDto>
    {
        public TenantResource(ILogger<TenantDto> logger) : base(logger)
        {
        }

        [HttpPost]
        public ActionResult Post(TenantDto tenant)
        {
            try
            {
                AppInstance.Current.Domain.Tenant.RegisterNewTenant(
                    tenant
                    );

                return Ok();
            }
            catch (Exception ex)
            {
                throw new ErrorException(ex.Message, ex);
            }
        }
    }
}
