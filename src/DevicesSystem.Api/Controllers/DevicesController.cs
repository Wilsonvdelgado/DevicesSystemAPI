using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevicesSystem.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly IDeviceService _deviceService;

        public DevicesController(IDeviceService deviceService)
        {
            _deviceService = deviceService;


        }
        

        [HttpPost]
        [ProducesResponseType(typeof(DeviceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] CreateDeviceRequest request)
        {
            var result = await _deviceService.Create(request);
            return Created(string.Empty, result);
        }
    }
}
