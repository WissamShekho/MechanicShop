using MechanicShop.Application.common.Interfaces;
using MechanicShop.Application.common.Models;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, Result<PaginatedList<CustomerDto>>>
{
    private IAppDbContext _context;
    public GetCustomersQueryHandler(IAppDbContext context)
    {
        _context = context;
    }
    public async Task<Result<PaginatedList<CustomerDto>>> Handle(GetCustomersQuery request, CancellationToken ct)
    {
        var pageCustomersIds = await _context.Customers.AsNoTracking()
                                                .OrderBy(c => c.Id)
                                                .Select(c => c.Id)
                                                .Skip(request.PageSize * (request.PageNumber - 1))
                                                .Take(request.PageSize)
                                                .ToListAsync(ct);

        var TotalCount = await _context.Customers.CountAsync(ct);

        var pageResult = _context.Customers.AsNoTracking()
                                           .Where(c => pageCustomersIds.Contains(c.Id))
                                           .Include(c => c.Vehicles)
                                           .OrderBy(c => c.Id)
                                           .ToDtos();

        if (pageResult.IsSuccess)
        {
            return new PaginatedList<CustomerDto>
            {
                Items = pageResult.Value,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = TotalCount,
                TotalPages = (int)Math.Ceiling((double)TotalCount / request.PageSize)
            };
        }

        return Result<PaginatedList<CustomerDto>>.Failure(pageResult.Errors);
    }
}