using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
{
    public UpdateVehicleCommandValidator()
    {
        RuleFor(v => v.LicensePlate).NotEmpty().MaximumLength(10);
        RuleFor(v => v.Make).NotEmpty().MaximumLength(30);
        RuleFor(v => v.Model).NotEmpty().MaximumLength(30);
        RuleFor(v => v.Year).InclusiveBetween(1950, DateTime.UtcNow.Year);
    }
}