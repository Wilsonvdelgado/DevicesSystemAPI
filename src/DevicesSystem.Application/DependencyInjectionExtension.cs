using DevicesSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesSystem.Application
{
    public static class DependencyInjectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IDeviceService, DeviceService>();

            services.AddAutoMapper(cfg => { }, typeof(AutoMapping));

        }
    }
}
