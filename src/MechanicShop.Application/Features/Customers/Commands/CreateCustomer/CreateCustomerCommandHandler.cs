using MechanicShop.Application.common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers;
using MechanicShop.Domain.Entities.Customers.Errors;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
{
    private IAppDbContext _context;
    public CreateCustomerCommandHandler(IAppDbContext context)
    {
        _context = context;
    }
    public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand command, CancellationToken ct)
    {
        var phone = command.Phone;
        var email = command.Email.ToLowerInvariant();
        var exists = _context.Customers.Any(c => c.Email == email || c.Phone == phone);

        if (exists)
            return CustomerErrors.CustomerExists();

        List<Vehicle> vehicles = [];

        foreach (var v in command.Vehicles)
        {
            var vehicleResult = Vehicle.Create(Guid.NewGuid(),
                                               v.LicensePlate.Trim(),
                                               v.Make.Trim(),
                                               v.Model.Trim(),
                                               v.Year);

            if (vehicleResult.IsError)
                return vehicleResult.Errors;

            vehicles.Add(vehicleResult.Value);
        }

        var customerResult = Customer.Create(Guid.NewGuid(),
                                       command.Name.Trim(),
                                       command.Email.Trim(),
                                       command.Phone.Trim(),
                                       vehicles);

        if (customerResult.IsError)
            return customerResult.Errors;

        _context.Customers.Add(customerResult.Value);
        await _context.SaveChangesAsync(ct);

        var customer = customerResult.Value;
        return customer.ToDto();
    }
}