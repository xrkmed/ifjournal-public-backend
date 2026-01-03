using MediatR;

namespace IFJournal.API.Features.News.GetNewsComment;

public record GetNewsCommentQuery(Guid NewsId, int Skip, int Take) : IRequest<GetNewsCommentResponse>;

public record GetNewsCommentResponse(List<NewsCommentDto> Items);

public record NewsCommentDto(
    Guid Id,
    string Content,
    string FullName,
    string? ProfilePhoto,
    DateTime TimeCreation);