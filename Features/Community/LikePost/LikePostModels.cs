using MediatR;

namespace IFJournal.API.Features.Community.LikePost;

public record LikePostCommand(Guid PostId) : IRequest<bool>;
