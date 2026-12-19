using Bogus;
using DevicesSystem.Domain.Entities;

namespace Devices.UnitTests
{
    public class DeviceFaker
    {
        private readonly Faker _faker = new();

        public Device Generate()
        {
            return new Device(
                _faker.Commerce.ProductName(),
                _faker.Company.CompanyName()
            );
        }

        public string GenerateName()
        {
            return _faker.Commerce.ProductName();
        }

        public string GenerateBrand()
        {
            return _faker.Company.CompanyName();
        }
    }
}
