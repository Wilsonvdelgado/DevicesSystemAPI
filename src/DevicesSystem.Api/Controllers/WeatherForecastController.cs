using Microsoft.AspNetCore.Mvc;

namespace DevicesSystem.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DevicesController : ControllerBase
    {
        [HttpGet()]
        public string Get()
        {
            return "ssW";
        }
    }
}
