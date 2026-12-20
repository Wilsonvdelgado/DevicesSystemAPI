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
        [ProducesResponseType(typeof(ResponseError), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetAllExpenses([FromQuery] string? brand, [FromQuery] DeviceState? state)
        {
            var response = await _deviceService.GetAll(brand, state);

            if (response.Count != 0)
                return Ok(response);

            return NoContent();
        }


        /*  [HttpGet]
          [Route("{id}")]
          [ProducesResponseType(typeof(ResponseExpenseJson), StatusCodes.Status200OK)]
          [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
          public async Task<IActionResult> GetById(
             [FromServices] IGetExpenseByIdUseCase useCase,
             [FromRoute] long id
             )
          {
              var response = await useCase.Execute(id);
              return Ok(response);

          }

          [HttpDelete]
          [Route("{id}")]
          [ProducesResponseType(StatusCodes.Status204NoContent)]
          [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
          public async Task<IActionResult> Delete(
             [FromServices] IDeleteExpenseUseCase useCase,
             [FromRoute] long id
             )
          {
              await useCase.Execute(id);
              return NoContent();
          }


          [HttpPut]
          [Route("{id}")]
          [ProducesResponseType(StatusCodes.Status204NoContent)]
          [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
          [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]

          public async Task<IActionResult> Register(
             [FromServices] IUpdateExpenseUseCase useCase,
             [FromRoute] long id,
             [FromBody] RequestExpenseJson request)
          {
              await useCase.Execute(id, request);
              return NoContent();
          }*/
    }
}
