using MediatR;

namespace IFJournal.API.Features.News.CreateNewsComment;

public record CreateNewsCommentCommand(
    string Content,
    Guid NewsArticleId
) : IRequest<CreateNewsCommentResponse>;

public record CreateNewsCommentResponse(Guid Id);

public record CreateNewsCommentBodyFormat(string Content);
