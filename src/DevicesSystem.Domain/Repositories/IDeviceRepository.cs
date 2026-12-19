using DevicesSystem.Domain.Entities;

namespace DevicesSystem.Domain.Repositories
{
    public interface  IDeviceRepository
    {
        Task Add(Device device);

        Task Commit();
    }
}
