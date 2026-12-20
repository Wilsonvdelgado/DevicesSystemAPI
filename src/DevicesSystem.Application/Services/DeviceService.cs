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

        public async Task<DeviceResponse> Update(int id, UpdateDeviceRequest request)
        {
            if (request.Name is null && request.Brand is null && request.State is null)
                throw new ErrorOnValidationException([AppMessages.PROVIDE_AT_LEAT_ONE_FIELD]);

            var device = await _deviceRepository.GetById(id)
                ?? throw new NotFoundException(AppMessages.DEVICE_NOT_FOUND);

            if (request.Name is not null || request.Brand is not null)
            {
                device.UpdateDetails(
                    request.Name ?? device.Name,
                    request.Brand ?? device.Brand);
            }

            if (request.State.HasValue)
                device.UpdateState(request.State.Value);

            _deviceRepository.Update(device);
            await _deviceRepository.Commit();

            return _mapper.Map<DeviceResponse>(device);
        }

        public async Task<DeviceResponse> GetById(int id)
        {
            var device = await _deviceRepository.GetById(id)
                ?? throw new NotFoundException(AppMessages.DEVICE_NOT_FOUND);

            return _mapper.Map<DeviceResponse>(device);
        }

        public async Task Delete(int id)
        {
            var device = await _deviceRepository.GetById(id)
                ?? throw new NotFoundException(AppMessages.DEVICE_NOT_FOUND);

            device.EnsureCanBeDeleted();
            _deviceRepository.Delete(device);
            await _deviceRepository.Commit();
        }
    }
}
