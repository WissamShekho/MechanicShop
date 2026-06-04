using MechanicShop.Domain.Common;

namespace MechanicShop.Domain.Entities;

public sealed class RefreshToken : AuditableEntity
{
    public DateTime ExpiresOnUtc { get; set; }
    public string Token { get; set; } = null!;
    public Guid UserId { get; set; }
}