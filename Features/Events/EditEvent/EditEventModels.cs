using MediatR;

namespace IFJournal.API.Features.Events.EditEvent;

public record EditEventCommand(
    Guid Id,
    string Title,
    string Description,
    string Location,
    DateTime StartTime,
    DateTime EndTime,
    [property: System.Text.Json.Serialization.JsonPropertyName("imageBase64")] string? ImageBase64
) : IRequest<EditEventResponse>;

public record EditEventResponse(Guid Id);
