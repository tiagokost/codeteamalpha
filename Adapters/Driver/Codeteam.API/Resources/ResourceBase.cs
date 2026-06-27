using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Codeteam.API.Resources
{
    public class ResourceBase<T> : ControllerBase
    {
        private readonly ILogger<T> _logger;

        public ResourceBase(ILogger<T> logger)
        {
            _logger = logger;
        }

        public override BadRequestObjectResult BadRequest([ActionResultObjectValue] object error)
        {

            return base.BadRequest(error);
        }

    }
}
