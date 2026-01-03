using MediatR;

namespace IFJournal.API.Features.News.CreateNews;

public record CreateNewsCommand(
    string Title,
    string Content,
    [property: System.Text.Json.Serialization.JsonPropertyName("areaId")] int NewsAreaId,
    bool IsGlobal
) : IRequest<CreateNewsResponse>;

public record CreateNewsResponse(Guid Id, string Title);
