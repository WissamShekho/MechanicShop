using MechanicShop.Application.common.Interfaces;
using MechanicShop.Application.common.Models;
using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(int PageSize,
                                       int PageNumber)
                                       : IRequest<Result<PaginatedList<CustomerDto>>>,
                                        ICachedQuery<Result<PaginatedList<CustomerDto>>>
{
    public string CacheKey => "Customers_List";

    public string[] Tags => ["Customers"];

    public TimeSpan Expiration => TimeSpan.FromMinutes(10);
}