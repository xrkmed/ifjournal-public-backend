using MediatR;

namespace IFJournal.API.Features.Events.DeleteEvent;

public record DeleteEventCommand(Guid EventId) : IRequest<bool>;
