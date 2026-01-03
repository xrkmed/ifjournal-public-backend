using MediatR;

namespace IFJournal.API.Features.Events.GetEventById;

public record GetEventByIdQuery(Guid Id) : IRequest<EventDetailDto>;

public record EventDetailDto(
    Guid Id,
    string Title,
    string Description,
    DateTime StartTime,
    DateTime EndTime,
    bool IsActive,
    string CampusName,
    string AuthorEvent,
    string AuthorPhotoUrl,
    string Location,
    string? ImageUrl,
    int SubscriberCount,
    bool IsUserSubscribed
);
