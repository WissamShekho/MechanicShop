using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Entities.WorkOrders.RepairTasks.Parts;

public sealed class Part : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public decimal Cost { get; private set; }
    public int Quantity { get; private set; }
}