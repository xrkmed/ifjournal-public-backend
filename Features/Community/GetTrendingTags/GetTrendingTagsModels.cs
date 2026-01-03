using MediatR;

namespace IFJournal.API.Features.Community.GetTrendingTags;

public record GetTrendingTagsQuery() : IRequest<GetTrendingTagsResponse>;

public record GetTrendingTagsResponse(List<TagDto> Items);

public record TagDto(
    int Id,
    string Name);
