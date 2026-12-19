using DevicesSystem.Domain;
using DevicesSystem.Domain.Entities;
using DevicesSystem.Domain.Enum;
using DevicesSystem.Exception;
using Shouldly;

namespace Devices.UnitTests
{
    public class EntityDeviceTest
    {
        private readonly DeviceFaker _deviceFaker = new();

        [Fact]
        public void Constructor_ShouldCreateDevice_WhenDataIsValid()
        {
            // Arrange
            var name = _deviceFaker.GenerateName();
            var brand = _deviceFaker.GenerateBrand();

            // Act
            var device = new Device(name, brand);

            // Assert
            device.Name.ShouldBe(name);
            device.Brand.ShouldBe(brand);
            device.State.ShouldBe(DeviceState.Available);
            device.CreationTime.ShouldNotBe(default);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_ShouldThrowException_WhenNameIsInvalid(string? name)
        {
            // Arrange
            var brand = _deviceFaker.GenerateBrand();

            // Act
            var exception = Should.Throw<DeviceDomainException>(
                () => new Device(name!, brand));

            // Assert
            exception.Message.ShouldBe(ResourceErrorMessages.NAME_REQUIRED);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_ShouldThrowException_WhenBrandIsInvalid(string? brand)
        {
            // Arrange
            var name = _deviceFaker.GenerateName();

            // Act
            var exception = Should.Throw<DeviceDomainException>(
                () => new Device(name, brand!));

            // Assert
            exception.Message.ShouldBe(ResourceErrorMessages.BRAND_REQUIRED);
        }

        [Fact]
        public void UpdateDetails_ShouldUpdateDetails_WhenDeviceIsNotInUse()
        {
            // Arrange
            var device = _deviceFaker.Generate();
            var newName = _deviceFaker.GenerateName();
            var newBrand = _deviceFaker.GenerateBrand();

            // Act
            device.UpdateDetails(newName, newBrand);

            // Assert
            device.Name.ShouldBe(newName);
            device.Brand.ShouldBe(newBrand);
        }

        [Fact]
        public void UpdateDetails_ShouldThrowException_WhenDeviceIsInUse()
        {
            // Arrange
            var device = _deviceFaker.Generate();
            device.UpdateState(DeviceState.InUse);

            // Act
            var exception = Should.Throw<DeviceDomainException>(
                () => device.UpdateDetails(
                    _deviceFaker.GenerateName(),
                    _deviceFaker.GenerateBrand()));

            // Assert
            exception.Message.ShouldBe(ResourceErrorMessages.CAN_NOT_UPDATE_NAME_OR_BRAND_IN_USE);
        }

        [Fact]
        public void UpdateState_ShouldUpdateState_WhenStateIsValid()
        {
            // Arrange
            var device = _deviceFaker.Generate();

            // Act
            device.UpdateState(DeviceState.InUse);

            // Assert
            device.State.ShouldBe(DeviceState.InUse);
        }

        [Fact]
        public void UpdateState_ShouldThrowException_WhenStateIsInvalid()
        {
            // Arrange
            var device = _deviceFaker.Generate();

            // Act
            var exception = Should.Throw<DeviceDomainException>(
                () => device.UpdateState((DeviceState)99));

            // Assert
            exception.Message.ShouldBe(ResourceErrorMessages.INVALID_DEVICE_STATE);
        }

        [Fact]
        public void EnsureCanBeDeleted_ShouldNotThrow_WhenDeviceIsNotInUse()
        {
            // Arrange
            var device = _deviceFaker.Generate();

            // Act & Assert
            Should.NotThrow(() => device.EnsureCanBeDeleted());
        }

        [Fact]
        public void EnsureCanBeDeleted_ShouldThrowException_WhenDeviceIsInUse()
        {
            // Arrange
            var device = _deviceFaker.Generate();
            device.UpdateState(DeviceState.InUse);

            // Act & Assert
            Should.Throw<DeviceDomainException>(
                () => device.EnsureCanBeDeleted());
        }
    }
}
