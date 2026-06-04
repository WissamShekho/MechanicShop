using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Make).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Year).InclusiveBetween(1950, DateTime.UtcNow.Year);
    }
}