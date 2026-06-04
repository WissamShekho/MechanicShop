using System.Net.Mail;
using System.Text.RegularExpressions;
using MechanicShop.Domain.Common;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Customers.Errors;
using MechanicShop.Domain.Common.Results;
namespace MechanicShop.Domain.Entities.Customers;

public sealed class Customer : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public List<Vehicle> Vehicles { get; private set;} = [];

    private Customer() {}

    private Customer(Guid id, string name, string email, string phone, List<Vehicle> vehicles)
    : base(id)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Vehicles = vehicles;
    }

    public static Result<Customer> Create(Guid id, string name, string email, string phone, List<Vehicle> vehicles)
    {
        if (string.IsNullOrWhiteSpace(name))
            return CustomerErrors.NameRequired();

        if (string.IsNullOrWhiteSpace(email))
            return CustomerErrors.EmailRequired();

        if (!MailAddress.TryCreate(email, out _))
            return CustomerErrors.InvalidEmail();

        if (string.IsNullOrWhiteSpace(phone))
            return CustomerErrors.PhoneNumberRequired();

        if (Regex.IsMatch(phone, @"\+?\d{7,15}$"))
            return CustomerErrors.InvalidPhoneNumber();

        // vehicles.ForEach(v => v.AssignToCustomer(id));

        return new Customer(id, name, email, phone, vehicles);
    }

    public Result<Updated> UpdatePersonalInfo(string name, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            return CustomerErrors.NameRequired();

        if (string.IsNullOrWhiteSpace(email))
            return CustomerErrors.EmailRequired();

        if (!MailAddress.TryCreate(email, out _))
            return CustomerErrors.InvalidEmail();

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return CustomerErrors.PhoneNumberRequired();

        if (Regex.IsMatch(phoneNumber, @"\+?\d{7,15}$"))
            return CustomerErrors.InvalidPhoneNumber();

        Name = name;
        Email = email;
        Phone = phoneNumber;

        return Results.Updated;
    }

    public Result<Updated> UpdateVehicles(List<Vehicle> incomingVehicles)
    {
        Vehicles.RemoveAll(existing => incomingVehicles.All(incoming => existing.Id != incoming.Id));

        foreach(var incoming in incomingVehicles)
        {
            var existing = Vehicles.FirstOrDefault(v => v.Id == incoming.Id);

            if (existing is null)
                Vehicles.Add(incoming);

            else
            {
                var updateResult = existing.Update(incoming.LicensePlate,
                                                   incoming.Make,
                                                   incoming.Model,
                                                   incoming.Year);

                if (updateResult.IsError)
                    return updateResult.Errors;
            }
        }

        return Results.Updated;
    }
}