using DevicesSystem.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesSystem.Application.DTOs.Requests
{
    public class CreateDeviceRequest
    {
        public string Name { get;  set; } = string.Empty;

        public string Brand { get;  set; } = string.Empty;

    }
}
