using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using IFJournal.API.Models;
using IFJournal.API.Services;

namespace IFJournal.API.Infrastructure.Data;

public class AuditingInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAuditInfo(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAuditInfo(DbContext? context)
    {
        if (context == null) return;

        var userId = currentUserService.UserId;
        var now = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.TimeCreation = now;
                entry.Entity.UserIdCreation = userId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.TimeModification = now;
                entry.Entity.UserIdModification = userId;

                // Keep creation data intact
                entry.Property(p => p.TimeCreation).IsModified = false;
                entry.Property(p => p.UserIdCreation).IsModified = false;
            }
        }
    }
}
