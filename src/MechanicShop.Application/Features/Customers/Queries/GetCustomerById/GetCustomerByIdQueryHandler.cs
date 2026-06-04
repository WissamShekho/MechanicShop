using MechanicShop.Application.common.Interfaces;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQueryHandler(IAppDbContext Context) : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken ct)
    {
        var Customer = await Context.Customers.AsNoTracking()
                                              .Include(c => c.Vehicles)
                                              .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        if (Customer is null)
            return CustomerErrors.CustomerNotFound();

        return Customer.ToDto();
    }
}