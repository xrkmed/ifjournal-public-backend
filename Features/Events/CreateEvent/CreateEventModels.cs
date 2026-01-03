using MediatR;

namespace IFJournal.API.Features.Events.CreateEvent;

public record CreateEventCommand(
    string Title,
    string Description,
    DateTime StartTime,
    DateTime EndTime,
    string Location,
    [property: System.Text.Json.Serialization.JsonPropertyName("imageBase64")] string? ImageBase64
) : IRequest<CreateEventResponse>;

public record CreateEventResponse(Guid Id);
