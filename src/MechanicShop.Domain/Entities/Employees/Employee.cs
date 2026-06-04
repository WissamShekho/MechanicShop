using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Entities.Employees;

public sealed class Employee : AuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    // public Role Role { get; set; } = null!;
}