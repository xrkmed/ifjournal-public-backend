using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Events.SubscribeEvent;

public class SubscribeEventHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<SubscribeEventCommand, bool>
{
    public async Task<bool> Handle(SubscribeEventCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var evt = await context.Events.FindAsync([request.EventId], cancellationToken);
        if (evt == null) throw new KeyNotFoundException("Evento não encontrado.");

        var subscription = await context.EventSubscriptions
            .FirstOrDefaultAsync(s => s.EventId == request.EventId && s.UserId == userId, cancellationToken);

        if (subscription != null)
        {
            context.EventSubscriptions.Remove(subscription);
            await context.SaveChangesAsync(cancellationToken);
            return false; // Action: Unsubscribed
        }

        // Add Logic for MaxParticipants if needed (Concurrency Check)
        // Currently model doesn't have MaxParticipants, so we just add subscription.

        context.EventSubscriptions.Add(new EventSubscription
        {
            EventId = request.EventId,
            UserId = userId,
            SubscribedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(cancellationToken);
        return true; // Action: Subscribed
    }
}
