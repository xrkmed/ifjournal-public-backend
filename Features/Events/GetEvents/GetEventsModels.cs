using MediatR;

namespace IFJournal.API.Features.Events.GetEvents;

public record GetEventsQuery(int Page = 1, int PageSize = 10, bool Expired = false) : IRequest<GetEventsResponse>;

public record GetEventsResponse(List<EventDto> Items, int TotalCount, int Page, int PageSize);

public record EventDto(
    Guid Id,
    string Title,
    string Description,
    DateTime StartTime,
    DateTime EndTime,
    bool IsActive,
    string CampusName,
    string AuthorEvent,
    string Location,
    string? ImageUrl,
    int SubscriberCount,
    bool IsUserSubscribed
);
