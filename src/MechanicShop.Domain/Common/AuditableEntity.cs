using System.Drawing;

namespace MechanicShop.Domain.Common;

public class AuditableEntity : Entity
{
    public string CreatedBy { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
    public DateTimeOffset ModifiedAtUtc { get; set; }

    protected AuditableEntity() { }

    protected AuditableEntity(Guid id): base(id){ }
}