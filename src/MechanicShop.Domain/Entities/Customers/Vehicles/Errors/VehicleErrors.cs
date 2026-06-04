using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Entities.Customers.Vehicles.Errors;

public static class VehicleErrors
{
    public static Error CustomerRequired()
    {
        return Error.Validation(nameof(CustomerRequired), "The Vehicle Must Belong to A Customer");
    }

    public static Error InvalidYear()
    {
        return Error.Validation(nameof(InvalidYear), "The Vehicle Must Belong to A Customer");
    }

    public static Error LicensePlateRequired()
    {
        return Error.Validation(nameof(LicensePlateRequired), "The Vehicle Must Belong to A Customer");
    }

    public static Error MakeRequired()
    {
        return Error.Validation(nameof(MakeRequired), "The Vehicle Must Belong to A Customer");
    }

    public static Error ModelRequired()
    {
        return Error.Validation(nameof(ModelRequired), "The Vehicle Must Belong to A Customer");
    }

    public static Error VehicleInfoRequired()
    {
        return Error.Validation(nameof(VehicleInfoRequired), "The Vehicle Must Belong to A Customer");
    }

    public static Error VehicleAlreadyExist()
    {
        return Error.Validation(nameof(VehicleAlreadyExist), "The Vehicle is Already Exist");
    }
}