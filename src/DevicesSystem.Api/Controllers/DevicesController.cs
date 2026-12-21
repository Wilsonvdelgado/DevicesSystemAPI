using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Application.Services;
using DevicesSystem.Domain.Enum;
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


        [HttpGet]
        [ProducesResponseType(typeof(List<DeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetAllExpenses([FromQuery] string? brand, [FromQuery] DeviceState? state)
        {
            var response = await _deviceService.GetAll(brand, state);

            if (response.Count != 0)
                return Ok(response);

            return NoContent();
        }

        [HttpPatch("{id:int}")]
        [ProducesResponseType(typeof(DeviceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateDeviceRequest request)
        {
            var response = await _deviceService.Update(id, request);
            return Ok(response);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DeviceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var response = await _deviceService.GetById(id);
            return Ok(response);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _deviceService.Delete(id);
            return NoContent();
        }

    }
}
