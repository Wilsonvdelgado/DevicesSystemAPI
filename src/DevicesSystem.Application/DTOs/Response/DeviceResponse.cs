using DevicesSystem.Domain.Enum;

namespace DevicesSystem.Application.DTOs.Response
{
    public class DeviceResponse
    {
        public int Id { get; set; }
        public string Name { get; private set; } = string.Empty;

        public string Brand { get; private set; } = string.Empty;

        public DeviceState State { get; private set; }

        public DateTime CreationTime { get; private set; }
    }
}
