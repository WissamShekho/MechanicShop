using MechanicShop.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MechanicShop.Infrastructure.Data.Interceptors;

// update username later
public sealed class AuditableEntityInterceptor(TimeProvider TimeProvider, string Name = "Wesam") : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is null)
            return result;

        var utcNow = TimeProvider.GetUtcNow();

        foreach (var entry in eventData.Context.ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                var entity = entry.Entity;

                entity.ModifiedAtUtc = utcNow;
                entity.ModifiedBy = Name; // update later

                if (entry.State is EntityState.Added)
                {
                    entity.CreatedAtUtc = utcNow;
                    entity.CreatedBy = Name; // update later
                }

            foreach (var referenceEntry in entry.References)
            {
                if (referenceEntry.TargetEntry is EntityEntry OwnerEntry
                    && OwnerEntry.Entity is AuditableEntity owner)
                {
                    OwnerEntry.State = EntityState.Modified;

                    owner.ModifiedAtUtc = utcNow;
                    owner.ModifiedBy = Name; // update later
                }
            }
        }
    }
        return base.SavingChanges(eventData, result);
    }
}
