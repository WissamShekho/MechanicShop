using MechanicShop.Application.Features.Customers.DTOs;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Entities.Customers;

namespace MechanicShop.Application.Features.Customers.Mappers;

public static class CustomerMapper
{
    public static Result<List<CustomerDto>> ToDtos(this IEnumerable<Customer> customers)
    {
        List<CustomerDto> customersDtos = [];

        foreach(var c in customers)
        {
            var cDtoResult = c.ToDto();

            if (cDtoResult.IsError)
                return cDtoResult.Errors;

            customersDtos.Add(cDtoResult.Value);
        }

        return customersDtos;
    }

    public static Result<CustomerDto> ToDto(this Customer customer)
    {
        if (customer is null)
            return Error.Failure("TransformationFailed", "customer object is null");

        var vehiclesResult = customer.Vehicles.ToDtos();

        if (vehiclesResult.IsError)
            return vehiclesResult.Errors;

        return new CustomerDto(customer.Id,
                               customer.Name,
                               customer.Email,
                               customer.Phone,
                               vehiclesResult.Value);
    }
}
