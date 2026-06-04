using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is Required")
                            .MaximumLength(100).WithMessage("Maximum Length of Name is 100 Character");

        RuleFor(x => x.Email).EmailAddress().WithMessage("Invalid Email")
                            .MaximumLength(100).WithMessage("Maximum Length of Email is 100 Character");

        RuleFor(x => x.Phone).NotEmpty().WithMessage("Phone Number is Required")
                            .Matches(@"^\+?\d{7,15}$").WithMessage("Phone Numbers Must be between 7-15 digits starts with '+'");

        RuleFor(x => x.Vehicles).NotEmpty().WithMessage("Vehicles List Must Have One Vehicle at Least");

        RuleForEach(x => x.Vehicles).SetValidator(new CreateVehicleCommandValidator());
        
    }
}