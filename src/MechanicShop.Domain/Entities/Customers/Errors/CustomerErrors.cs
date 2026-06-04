using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Entities.Customers.Errors;

public static class CustomerErrors
{
    public static Error CustomerNotFound()
    {
        return Error.Validation("CustomerError.CustomerNotFound", "Customer is not Found");
    }
    
    public static Error NameRequired()
    {
        return Error.Validation("CustomerError.NameRequired", "Name is Required");
    }

    public static Error EmailRequired()
    {
        return Error.Validation("CustomerError.EmailRequired", "Email is Required");
    }

    public static Error InvalidEmail()
    {
        return Error.Validation("CustomerError.InvalidEmail", "Email is Invalid");
    }

    public static Error PhoneNumberRequired()
    {
        return Error.Validation("CustomerError.PhoneNumberRequired", "Phone Number is Required");
    }

    public static Error InvalidPhoneNumber()
    {
        return Error.Validation("CustomerError.InvalidPhoneNumber", "Phone Number is Invalid");
    }

    public static Error CustomerExists()
    {
        return Error.Validation(nameof(CustomerExists), "The Customer is Already Exists");
    }

    public static Error EmailReserved()
    {
        return Error.Validation(nameof(EmailReserved), "Email Belongs to Another Customer");
    }

    public static Error PhoneReserved()
    {
        return Error.Validation(nameof(PhoneReserved), "The Phone Number Belongs to Another Customer");
    }

}