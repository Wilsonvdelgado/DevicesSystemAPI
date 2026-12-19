
using DevicesSystem.Domain.Entities;
using DevicesSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesSystem.Infrastructure.Repositories
{
    internal class DeviceRepository : IDeviceRepository
    {
        private readonly DeviceSystemDbContext _context;

        public DeviceRepository(DeviceSystemDbContext dbContext)
        {
            _context = dbContext;
        }
        public async Task Add(Device expense)
        {
            await _context.Devices.AddAsync(expense);
        }

        public async Task Commit()
        {
            await _context.SaveChangesAsync();
        }
    }
}
