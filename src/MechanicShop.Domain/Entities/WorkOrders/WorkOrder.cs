using System.Data;
using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Entities.Customers.Vehicles;
using MechanicShop.Domain.Entities.Employees;
using MechanicShop.Domain.Entities.WorkOrders.Invoices;
using MechanicShop.Domain.Entities.WorkOrders.RepairTasks;
using MechanicShop.Domain.Entities.WorkOrders.Enum;

namespace MechanicShop.Domain.Entities.WorkOrders;

public sealed class WorkOrder : AuditableEntity
{
    public IEnumerable<RepairTask> RepairTasks { get; private set; } = [];
    public Guid LaborId { get; private set; }
    public Employee Labor { get; private set; }
    public decimal TotalLaborCost => RepairTasks.Sum(rt => rt.LaborCost);
    public Guid VehicleId { get; private set; }
    public Vehicle VehicleInfo { get; private set; }
    public decimal TotalPartsCost => RepairTasks.SelectMany(rt => rt.Parts).Sum(p => p.Cost);
    public decimal TotalCost => TotalPartsCost + TotalLaborCost;
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public bool IsEditable => State == WorkOrderState.InProgress;
    public decimal Tax { get; private set; } = MechanicShopConstants.TaxRate;
    public decimal? Discount { get; private set; }
    public Invoice? InvoiceInfo { get; private set; }
    public WorkOrderState State {get; private set; }
    public Spot Spot { get; private set; }

    private WorkOrder() {}

    private WorkOrder(Guid id, Guid vehicleId, DateTimeOffset startAt,DateTimeOffset endAt, Guid laborId, Spot spot)
    : base(id)
    {
        VehicleId = vehicleId;
        StartAt = startAt;
        EndAt = endAt;
        LaborId = laborId;
        Spot = spot;
    }

    public static WorkOrder Create(Guid id, Guid vehicleId, DateTimeOffset startAt,DateTimeOffset endAt, Guid laborId, Spot spot)
    {
        // Validation


        return new(id, vehicleId, startAt, endAt, laborId, spot);
    }
}
