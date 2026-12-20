using AutoMapper;
using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Application.DTOs.Response;
using DevicesSystem.Domain.Entities;
using DevicesSystem.Domain.Enum;
using DevicesSystem.Domain.Repositories;
using DevicesSystem.Exception;

namespace DevicesSystem.Application.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _deviceRepository;
        private readonly IMapper _mapper;

        
        public DeviceService(IDeviceRepository deviceRepository, IMapper mapper)
        {
            _deviceRepository = deviceRepository;
            _mapper = mapper;
        }
     
        public async Task<DeviceResponse> Create( CreateDeviceRequest request )
        {
            ValidateCreate(request);
            var entity = _mapper.Map<Device>(request);
            await _deviceRepository.Add(entity);
            await _deviceRepository.Commit();
            return _mapper.Map<DeviceResponse>(entity);
        }

        private void ValidateCreate(CreateDeviceRequest request)
        {

            var validator = new DeviceValidation();
            var result = validator.Validate(request);

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }

        public async Task<List<DeviceResponse>> GetAll(string? brand, DeviceState? state)
        {
            var devices = await _deviceRepository.GetAll(brand, state);
            return _mapper.Map<List<DeviceResponse>>(devices);
        }
    }
}
