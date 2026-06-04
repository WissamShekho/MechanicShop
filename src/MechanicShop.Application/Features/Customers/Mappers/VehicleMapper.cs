using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers.Vehicles;

namespace MechanicShop.Application.Features.Customers.Mappers;

public static class VehicleMapper
{
    public static Result<VehicleDto> ToDto(this Vehicle vehicle)
    {
        if (vehicle is null)
            return Error.Failure("TransformationFailed", "Vehicle Object is Null");

        return new VehicleDto(vehicle.Id,
                              vehicle.CustomerId,
                              vehicle.LicensePlate,
                              vehicle.Make,
                              vehicle.Model,
                              vehicle.Year);

    }

    public static Result<List<VehicleDto>> ToDtos(this IEnumerable<Vehicle> vehicles)
    {
        List<VehicleDto> vehicleDtos = [];

        foreach(var v in vehicles)
        {
            var vDtoResult = v.ToDto();

            if (vDtoResult.IsError)
                return vDtoResult.Errors;

            vehicleDtos.Add(vDtoResult.Value);
        }

        return vehicleDtos;
    }
}