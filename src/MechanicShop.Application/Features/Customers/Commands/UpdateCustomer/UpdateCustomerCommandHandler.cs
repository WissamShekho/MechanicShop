using MechanicShop.Application.common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers.Errors;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler(IAppDbContext context) : IRequestHandler<UpdateCustomerCommand, Result<Updated>>
{
    public async Task<Result<Updated>> Handle(UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
       var customer = await context.Customers.Include(c => c.Vehicles)
            .SingleOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (customer is null)
            return CustomerErrors.CustomerNotFound();


        List<Vehicle> vehicles = [];

        foreach (var v in command.Vehicles)
        {
            var vehicleId = v.Id ?? Guid.NewGuid();

            var vehicleResult = Vehicle.Create(vehicleId,
                                               v.LicensePlate.Trim(),
                                               v.Make.Trim(),
                                               v.Model.Trim(),
                                               v.Year);

            if (vehicleResult.IsError)
                return vehicleResult.Errors;

            vehicles.Add(vehicleResult.Value);
        }

        var customerResult = customer.UpdatePersonalInfo(command.Name.Trim(),
                                                         command.Email.Trim(),
                                                         command.PhoneNumber.Trim());

        if (customerResult.IsError)
            return customerResult;

        var vehiclesResult = customer.UpdateVehicles(vehicles);

        if (vehiclesResult.IsError)
            return vehiclesResult;

        await context.SaveChangesAsync(cancellationToken);
        return Results.Updated;
    }
}