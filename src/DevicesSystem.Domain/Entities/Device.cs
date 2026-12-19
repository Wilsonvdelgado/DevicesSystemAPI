using DevicesSystem.Domain.Enum;

namespace DevicesSystem.Domain.Entities
{
    public class Device
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Brand { get; private set; } = string.Empty;

        public DeviceState State { get; private set; }

        public DateTime CreationTime { get; private set; }

        public Device(string name, string brand)
        {
            Name = name;
            Brand = brand;
            State = DeviceState.Available;
            CreationTime = DateTime.UtcNow;
        }

    }
}
