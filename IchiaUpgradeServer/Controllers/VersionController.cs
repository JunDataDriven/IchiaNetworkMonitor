using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IchiaUpgradeServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VersionController : ControllerBase
    {
        private readonly ILogger<VersionController> _logger;
        private readonly IConfiguration _configuration;

        public VersionController(ILogger<VersionController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetVersion()
        {
            var upgradeInfo = _configuration.GetSection("UpgradeInfo");
            
            var version = upgradeInfo.GetValue<string>("Version") ?? "1.0.0.0";
            var downloadUrl = upgradeInfo.GetValue<string>("DownloadUrl") ?? "";

            var result = new
            {
                Version = version,
                DownloadUrl = downloadUrl
            };

            return Ok(result);
        }
    }
}
