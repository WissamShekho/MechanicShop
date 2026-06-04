using System.Data;
using System.Data.SqlTypes;
using FluentValidation;

namespace MechanicShop.Application.Features.Customers.Commands.DeleteCustomer;

public sealed class DeleteCustomerCommandValidator : AbstractValidator<DeleteCustomerCommand>
{
    public DeleteCustomerCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty().WithMessage("Customer Id is Required");
    }
}