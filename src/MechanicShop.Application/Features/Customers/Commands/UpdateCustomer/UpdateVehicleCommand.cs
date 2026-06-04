using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer;

public sealed record UpdateVehicleCommand(Guid? Id,
                                          Guid CustomerId,
                                          string LicensePlate,
                                          string Make,
                                          string Model,
                                          int Year) : IRequest<Result<VehicleDto>>;