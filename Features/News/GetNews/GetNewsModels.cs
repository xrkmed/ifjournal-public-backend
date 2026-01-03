using MediatR;

namespace IFJournal.API.Features.News.GetNews;

public record GetNewsQuery(Guid Id) : IRequest<GetNewsResponse>;

public record GetNewsResponse(NewsDetailDto Item);

public record NewsDetailDto(
    Guid Id,
    string Title,
    string Content,
    DateTime PublishedAt,
    int ViewCount,
    string CampusName,
    string CreatedBy,
    string CreatedByPhotoUrl,
    string AreaName,
    int AreaId,
    int LikesCount,
    int CommentsCount,
    bool IsGlobal,
    string UserReaction = "");
