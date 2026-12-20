using DevicesSystem.Domain.Enum;

namespace DevicesSystem.Application.DTOs.Requests
{
    public class UpdateDeviceRequest
    {
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public DeviceState? State { get; set; }
    }
}
