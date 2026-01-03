using MediatR;

namespace IFJournal.API.Features.News.GetNewsFeed;
/*
        search: applied search can be string, empty or null,
        category: null, all or something string else
        orderBy could be "trending" | "latest" | "foryou" | "all"
        dateRange: filters.dateRange: "all" | "today" | "week" | "month"
        */

public record GetNewsFeedQuery(string? Search = null, int Page = 1, int PageSize = 10, string? Category = null, string? OrderBy = null, string? DateRange = null) : IRequest<GetNewsFeedResponse>;

public record GetNewsFeedResponse(List<NewsFeedItemDto> Items, int TotalCount, int Page, int PageSize);

public record NewsFeedItemDto(
    Guid Id,
    string Title,
    string Summary, // Truncated content
    string AreaName,
    DateTime PublishedAt,
    int ViewCount,
    string CampusName,
    int LikesCount,
    int CommentsCount,
    bool IsGlobal,
    string userReaction = ""
);
