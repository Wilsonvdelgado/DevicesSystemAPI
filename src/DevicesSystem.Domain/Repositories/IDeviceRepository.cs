using DevicesSystem.Domain.Entities;
using DevicesSystem.Domain.Enum;

namespace DevicesSystem.Domain.Repositories
{
    public interface  IDeviceRepository
    {
        Task Add(Device device);
        Task<List<Device>> GetAll(string? brand, DeviceState? state);
        Task<Device?> GetById(long id);
        void Update(Device device);
        void Delete(Device device);

        Task Commit();
    }
}
