using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand(string Name,
                                           string Email,
                                           string Phone,
                                           List<CreateVehicleCommand> Vehicles) : IRequest<Result<CustomerDto>>;
