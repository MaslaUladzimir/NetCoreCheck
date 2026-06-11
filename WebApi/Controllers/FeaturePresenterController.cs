using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApi.Configuration;

namespace WebApi.Controllers
{
    public class FeaturePresenterController : CommonController
    {
        private IOptionsMonitor<ConfigurableOptions> _options;

        public FeaturePresenterController(IOptionsMonitor<ConfigurableOptions> options)
        {
            _options = options;

        }

        [HttpGet("CompanyName", Name = "GetCompanyName")]
        public string GetCompanyName()
        {
            return _options.CurrentValue.CompanyName;
        }

        
        [HttpGet("Divide/{Numerator}/{Denominator}")]
        public IActionResult Divide(double Numerator, double Denominator)
        {
            if (Denominator == 0)
            {
                return BadRequest();
            }

            return Ok(Numerator / Denominator);
        }
    }
}
