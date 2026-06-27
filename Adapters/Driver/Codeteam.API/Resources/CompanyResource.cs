using System.Collections.Generic;
using Codeteam.API.Dto;
using Codeteam.API.Mappers;
using Codeteam.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Codeteam.API.Controllers
{
    [ApiController]
    [Route("company")]
    public class CompanyResource : ControllerBase
    {
        private readonly ILogger<CompanyResource> _logger;

        public CompanyResource(ILogger<CompanyResource> logger)
        {
            _logger = logger;
        }

        [HttpPost("register-association-type")]
        public ActionResult RegisterCompanyAssociationType([FromBody]string typeName)
        {
            _logger.Log(LogLevel.Information,"Begin Request: register-association-type");
            AppInstance.Current.Domain.Company.RegisterCompanyTypeList(new List<CompanyAssociationType> { typeName });
            _logger.Log(LogLevel.Information, "End Request: register-association-type");

            return Ok();
        }
        [HttpPost("register-category")]
        public ActionResult RegisterCompanyCategory([FromBody]string categoryName)
        {
            AppInstance.Current.Domain.Company.RegisterCompanyCategoryList(new List<CompanyCategory> { categoryName });
            return Ok();
        }

        [HttpPost("categories")]
        public ActionResult ListCompanyCategory([FromBody]string categoryName)
        {
            var category = new CompanyCategory()
            {
                Name = categoryName
            };
            return Ok(AppInstance.Current.Domain.Company.GetCategories(category));
        }

        [HttpPost("association-type")]
        public ActionResult ListAssociationType([FromBody]string name)
        {
            var type = new CompanyAssociationType()
            {
                Description = name
            };

            return Ok(AppInstance.Current.Domain.Company.GetAssociationType(type));
        }

        [HttpPost("register-company")]
        public ActionResult<CompanyDto> Register([FromBody]CompanyDto company)
        {
            var obj = DomainMapper.Instance.Map<Company>(company);
            AppInstance.Current.Domain.Company.RegisterNewCompany(obj);
            var companyRegister = AppInstance.Current.Domain.Company.GetByName(obj);

            return Ok((CompanyDto)companyRegister);
        }

        [HttpDelete("delete-company")]
        public ActionResult<CompanyDto> Delete(CompanyDto company)
        {

            AppInstance.Current.Domain.Company.RemoveCompany((Company)company);

            return Ok();
        }

        [HttpPost("list")]
        public ActionResult<ICollection<CompanyDto>> List([FromBody]CompanyDto filter)
        {
            return Ok(AppInstance.Current.Domain.Company.Get((Company)filter));
        }
    }
}
