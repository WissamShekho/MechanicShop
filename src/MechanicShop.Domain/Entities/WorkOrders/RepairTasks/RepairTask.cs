using MechanicShop.Domain.Common;
using MechanicShop.Domain.Entities.WorkOrders.RepairTasks.Parts;

namespace MechanicShop.Domain.Entities.WorkOrders.RepairTasks;

public sealed class RepairTask : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public TimeSpan EstimatedDuration { get; private set; }
    public decimal LaborCost { get; private set; }
    public IEnumerable<Part> Parts { get; private set; } = [];
    public decimal TotalCost { get; private set; }
}