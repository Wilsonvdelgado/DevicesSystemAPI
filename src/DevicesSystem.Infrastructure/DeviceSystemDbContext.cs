using DevicesSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace DevicesSystem.Infrastructure
{
    internal class DeviceSystemDbContext : DbContext
    {
        public DeviceSystemDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Device> Devices { get; set; }
    }
}
