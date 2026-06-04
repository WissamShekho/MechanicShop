using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MediatR;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateVehicleCommand(string LicensePlate,
                                          string Make,
                                          string Model,
                                          int Year) : IRequest<Result<VehicleDto>>;
