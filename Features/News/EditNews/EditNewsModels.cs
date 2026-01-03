using MediatR;

namespace IFJournal.API.Features.News.EditNews;

public record EditNewsCommand(
    Guid Id,
    string Title,
    string Content,
    [property: System.Text.Json.Serialization.JsonPropertyName("areaId")] int NewsAreaId
) : IRequest<EditNewsResponse>;

public record EditNewsResponse(Guid Id);
