namespace MechanicShop.Domain.Entities;

public sealed class InvoiceLineItem
{
    public Guid InvoiceId { get; set; }
    public string Description { get; set; } = null!;
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}