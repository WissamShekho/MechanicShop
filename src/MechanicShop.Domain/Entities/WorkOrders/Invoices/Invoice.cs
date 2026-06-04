using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Entities.WorkOrders.Invoices;

public sealed class Invoice : AuditableEntity
{
    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrderInfo { get; private set; }
    public decimal Total { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public IEnumerable<LineItem> LineItems { get; private set; } = [];
    // public Status Status { get; set; }
    public DateTime IssuedAtUtc { get; private set; }
    public DateTime PaidAtUtc { get; private set; }
}

public sealed class LineItem
{
    public Guid InvoiceId { get; set; }
    public string Description {get; set; } = null!;
    public int Quantity { get; set; }
    public int LineNumber { get; set; }
    public decimal LineTotal { get; set; }
    public decimal UnitPrice { get; set; }
}