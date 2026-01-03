
using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Events.DeleteEvent;

public class DeleteEventHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<DeleteEventCommand, bool>
{
    public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var evt = await context.Events.FindAsync([request.EventId], cancellationToken);
        if (evt == null) throw new KeyNotFoundException("Evento não encontrado.");

        evt.IsDeleted = true;
        evt.DeletedAt = DateTime.UtcNow;
        evt.DeletedBy = userId;
        context.Update(evt);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
