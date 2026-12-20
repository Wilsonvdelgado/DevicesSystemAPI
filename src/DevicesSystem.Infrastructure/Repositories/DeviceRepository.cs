
using DevicesSystem.Domain.Entities;
using DevicesSystem.Domain.Enum;
using DevicesSystem.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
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

        public async Task<List<Device>> GetAll(string? brand, DeviceState? state)
        {
            var query = _context.Devices.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(device => device.Brand == brand.Trim());

            if (state.HasValue)
                query = query.Where(device => device.State == state.Value);

            return await query
                .OrderBy(device => device.Id)
                .ToListAsync();
        }

        public async Task<Device?> GetById(long id)
        {
            return await _context.Devices.FirstOrDefaultAsync(device => device.Id == id);
        }

        public void Update(Device device)
        {
            _context.Devices.Update(device);
        }

        public void Delete(Device device)
        {
            _context.Devices.Remove(device);
        }
    }
}
