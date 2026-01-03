using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Events.GetEvents;

public class GetEventsHandler(AppDbContext context, ICurrentUserService currentUserService) : IRequestHandler<GetEventsQuery, GetEventsResponse>
{
    public async Task<GetEventsResponse> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == currentUserService.UserId, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Usuário não encontrado");
        }

        var now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

        var query = context.Events
            .Include(e => e.Subscriptions)
            .Include(e => e.UserCreation)
            .Include(e => e.Campus)
            .AsNoTracking()
            .Where(e => e.CampusId == user.Profile!.CampusId && (request.Expired ? e.EndTime < now : e.EndTime > now) && !e.IsDeleted)
            .OrderBy(e => e.StartTime);

        var totalCount = await query.CountAsync(cancellationToken);

        var rawItems = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Description,
                e.StartTime,
                e.EndTime,
                CampusName = e.Campus!.Name,
                AuthorName = e.UserCreation!.FullName,
                e.Location,
                e.ImageUrl,
                SubscriptionsCount = e.Subscriptions.Count,
                IsUserSubscribed = e.Subscriptions.Any(s => s.UserId == currentUserService.UserId)
            })
            .ToListAsync(cancellationToken);

        var items = rawItems.Select(e => new EventDto(
            e.Id,
            e.Title,
            e.Description.Length > 100 ? string.Concat(e.Description.AsSpan(0, 100), "...") : e.Description,
            e.StartTime,
            e.EndTime,
            e.EndTime > now,
            e.CampusName,
            e.AuthorName,
            e.Location,
            e.ImageUrl,
            e.SubscriptionsCount,
            e.IsUserSubscribed
        )).ToList();

        return new GetEventsResponse(items, totalCount, request.Page, request.PageSize);
    }
}
