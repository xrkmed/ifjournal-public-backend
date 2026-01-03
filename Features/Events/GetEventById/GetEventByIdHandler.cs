using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Events.GetEventById;

public class GetEventByIdHandler(AppDbContext context, ICurrentUserService currentUserService) : IRequestHandler<GetEventByIdQuery, EventDetailDto>
{
    public async Task<EventDetailDto> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == currentUserService.UserId, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Usuário não encontrado");
        }

        var query = await context.Events
            .Include(e => e.Subscriptions)
            .Include(e => e.UserCreation)
                .ThenInclude(u => u.Profile)
            .Include(e => e.Campus)
            .Where(e => e.Id == request.Id && e.CampusId == user.Profile!.CampusId && !e.IsDeleted)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (query == null)
        {
            throw new UnauthorizedAccessException("Evento não encontrado");
        }

        if (query.Campus == null)
        {
            throw new UnauthorizedAccessException("Campus não encontrado");
        }

        if (query.UserCreation == null)
        {
            throw new UnauthorizedAccessException("Usuário não encontrado");
        }

        if (query.UserCreation.Profile == null)
        {
            throw new UnauthorizedAccessException("Perfil do usuário não encontrado");
        }

        return new EventDetailDto(
                query.Id,
                query.Title,
                query.Description,
                query.StartTime,
                query.EndTime,
                query.EndTime > DateTime.Now,
                query.Campus!.Name,
                query.UserCreation!.FullName,
                query.UserCreation!.Profile!.PhotoUrl ?? string.Empty,
                query.Location,
                query.ImageUrl,
                query.Subscriptions.Count,
                query.Subscriptions.Any(s => s.UserId == currentUserService.UserId)
            );
    }
}
