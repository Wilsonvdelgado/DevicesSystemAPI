using AutoMapper;
using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevicesSystem.Application
{
    public class AutoMapping : Profile
    {

        public AutoMapping(){
            RequestToEntity();
            EntityToResponse();
                }

        private void RequestToEntity()
        {
            CreateMap<CreateDeviceRequest, Device>();

        }

        private void EntityToResponse()
        {
            CreateMap<Device, DeviceResponse>();
         
        }


    }

   
}
