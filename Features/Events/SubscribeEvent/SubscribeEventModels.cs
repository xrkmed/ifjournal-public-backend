using MediatR;

namespace IFJournal.API.Features.Events.SubscribeEvent;

public record SubscribeEventCommand(Guid EventId) : IRequest<bool>;
