using DevicesSystem.Domain.Enum;
using DevicesSystem.Exception;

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
            ValidateDetails(name, brand);
            Name = name;
            Brand = brand;
            State = DeviceState.Available;
            CreationTime = DateTime.UtcNow;
        }

        private void ValidateDetails(string name, string brand)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DeviceDomainException(ResourceErrorMessages.NAME_REQUIRED);

            if (string.IsNullOrWhiteSpace(brand))
                throw new DeviceDomainException(ResourceErrorMessages.BRAND_REQUIRED);

        }

        public void UpdateDetails(string name, string brand)
        {
            EnsureCanUpdateDetails();
            ValidateDetails(name, brand);

            Name = name;
            Brand = brand;
        }


        public void UpdateState(DeviceState state)
        {
            if (!System.Enum.IsDefined(state))
                throw new DeviceDomainException(ResourceErrorMessages.INVALID_DEVICE_STATE);

            State = state;
        }

        public void EnsureCanBeDeleted()
        {
            if (State == DeviceState.InUse)
            {
                throw new DeviceDomainException(ResourceErrorMessages.CAN_NOT_DELETE_DEVICE_IN_USE);
            }
        }

        private void EnsureCanUpdateDetails()
        {
            if (State == DeviceState.InUse)
            {
                throw new DeviceDomainException(ResourceErrorMessages.CAN_NOT_UPDATE_NAME_OR_BRAND_IN_USE);
            }
        }


    }
}
