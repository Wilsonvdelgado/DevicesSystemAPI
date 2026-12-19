using DevicesSystem.Application.DTOs.Requests;
using DevicesSystem.Domain;
using FluentValidation;

namespace DevicesSystem.Application.Services
{
    public class DeviceValidation : AbstractValidator<CreateDeviceRequest>
    {
        public DeviceValidation()
        {
            RuleFor(expense => expense.Name).NotEmpty().WithMessage(ResourceErrorMessages.NAME_REQUIRED);
            RuleFor(expense => expense.Brand).NotEmpty().WithMessage(ResourceErrorMessages.BRAND_REQUIRED);

        }

    }

}
