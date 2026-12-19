using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;

namespace DevicesSystem.Application.Services
{
    public interface IDeviceService
    {
        Task<DeviceResponse> Create(CreateDeviceRequest request);
    }
}
