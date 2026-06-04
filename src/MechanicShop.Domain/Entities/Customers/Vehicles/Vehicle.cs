using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers.Vehicles.Errors;

namespace MechanicShop.Domain.Entities.Customers.Vehicles;

public sealed class Vehicle : AuditableEntity
{
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public string LicensePlate { get; private set; } = string.Empty;
    public string Make { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public string VehicleInfo => $"{Make} | {Model} | {Year}";

    public int Year { get; private set; }

    private Vehicle() { }

    private Vehicle(Guid id,
                    string licensePlate,
                    string make,
                    string model,
                    int year)
                    : base(id)
    {
        LicensePlate = licensePlate;
        Make = make;
        Model = model;
        Year = year;
    }

    public static Result<Vehicle> Create(Guid id,
                                         string licensePlate,
                                         string make,
                                         string model,
                                         int year)
    {

        if (string.IsNullOrWhiteSpace(licensePlate))
            return VehicleErrors.LicensePlateRequired();

        if (string.IsNullOrWhiteSpace(make))
            return VehicleErrors.MakeRequired();

        if (string.IsNullOrWhiteSpace(model))
            return VehicleErrors.ModelRequired();

        if (DateOnly.MinValue.Year > year || DateTime.UtcNow.Year < year)
            return VehicleErrors.InvalidYear();

        return new Vehicle(id, licensePlate, make, model, year);
    }


    public Result<Updated> Update(string licensePlate,
                                         string make,
                                         string model,
                                         int year)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            return VehicleErrors.LicensePlateRequired();

        if (string.IsNullOrWhiteSpace(make))
            return VehicleErrors.MakeRequired();

        if (string.IsNullOrWhiteSpace(model))
            return VehicleErrors.ModelRequired();

        if (DateOnly.MinValue.Year > year || DateTime.UtcNow.Year < year)
            return VehicleErrors.InvalidYear();

        LicensePlate = licensePlate;
        Make = make;
        Model = model;
        Year = year;

        return Results.Updated;
    }
    // public Result<Updated> AssignToCustomer(Guid id)
    // {
    //     CustomerId = id;
    //     return SuccessResults.Updated;
    // }
}