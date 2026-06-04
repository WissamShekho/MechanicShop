namespace MechanicShop.Application.Features.Customers.DTOs;

public sealed record CustomerDto(Guid Id,
                                string Name,
                                string Email,
                                string PhoneNumber,
                                List<VehicleDto> Vehicles);
