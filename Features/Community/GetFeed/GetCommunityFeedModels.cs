using MediatR;

namespace IFJournal.API.Features.Community.GetFeed;

public record GetCommunityFeedQuery(string? Search = null, string? SortBy = null, string? DateRange = null, int Page = 1, int PageSize = 10, string? Tags = null) : IRequest<GetCommunityFeedResponse>;

public record GetCommunityFeedResponse(List<CommunityPostDto> Items, int TotalCount, int Page, int PageSize);

public record CommunityPostDto(
    Guid Id,
    string Content,
    string? ImageUrl,
    bool IsAnonymous,
    string AuthorName, // "Anônimo" or Name
    string? AuthorPhoto,
    string AuthorCourse,
    DateTime PublishedAt,
    int LikeCount,
    int CommentCount,
    List<string> Tags,
    bool allowComments,
    string? userReaction
);
