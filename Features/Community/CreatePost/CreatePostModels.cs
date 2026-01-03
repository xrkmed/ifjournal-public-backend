using MediatR;

namespace IFJournal.API.Features.Community.CreatePost;

public record CreatePostCommand(
    string Content,
    string? ImageUrl,
    bool IsAnonymous,
    bool CommentsEnabled,
    List<string> Tags
) : IRequest<CreatePostResponse>;

public record CreatePostResponse(Guid Id);
