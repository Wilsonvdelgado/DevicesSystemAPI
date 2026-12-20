using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Domain.Enum;

namespace DevicesSystem.Application.Services
{
    public interface IDeviceService
    {
        Task<DeviceResponse> Create(CreateDeviceRequest request);
        Task<List<DeviceResponse>> GetAll(string? brand, DeviceState? state);
        Task<DeviceResponse> Update(int id, UpdateDeviceRequest request);
        Task<DeviceResponse> GetById(int id);
        Task Delete(int id);
    }
}
