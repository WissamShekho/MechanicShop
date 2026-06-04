using MechanicShop.Application.common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommandHandler(IAppDbContext Context) : IRequestHandler<DeleteCustomerCommand, Result<Deleted>>
{
    public async Task<Result<Deleted>> Handle(DeleteCustomerCommand request, CancellationToken ct)
    {
        var customer = await Context.Customers.AsNoTracking()
                                        .Include(c => c.Vehicles)
                                        .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        if (customer is null)
            return CustomerErrors.CustomerNotFound();
        /*
            we should validate if there is no (past, scheduled or in-progress) work orders here 
        */
        Context.Customers.Remove(customer);
        await Context.SaveChangesAsync(ct);
        return Results.Deleted;
    }
}