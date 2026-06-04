namespace MechanicShop.Application.Features.Customers.DTOs;

public sealed record VehicleDto(Guid Id,
                                Guid CustomerId,
                                string LicensePlate,
                                string Make,
                                string Model,
                                int Year);