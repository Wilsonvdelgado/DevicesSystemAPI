using DevicesSystem.Domain.Repositories;
using DevicesSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevicesSystem.Infrastructure
{
    public static class DependencyInjectionExtension
    {
        public static void AddInfrastucture(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("connection");
            services.AddDbContext<DeviceSystemDbContext>(config => config.UseSqlServer(connectionString));


            services.AddScoped<IDeviceRepository, DeviceRepository>();
        }

        //public static void InitializeDatabase(this IServiceProvider serviceProvider)
        //{
        //    using var scope = serviceProvider.CreateScope();
        //    var context = scope.ServiceProvider.GetRequiredService<DeviceSystemDbContext>();
        //    context.Database.EnsureCreated();
        //}
    }
}

