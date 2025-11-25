using FirstHomeworkArchitecture.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstHomeworkArchitecture.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class IpController : ControllerBase
    {
        private readonly IIpService _ipService;

        public IpController(IIpService ipService)
        {
            _ipService = ipService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var (ip, source) = await _ipService.GetPublicIpAsync();
            return Ok(new
            {
                myIP = ip,
                source
            });
        }
    }
}
