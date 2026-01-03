using MediatR;

namespace IFJournal.API.Features.Community.CreateComment;

public record CreateCommentCommand(Guid PostId, string Content) : IRequest<CreateCommentResponse>;

public record CreateCommentResponse(Guid Id, string Content, DateTime TimeCreation);
