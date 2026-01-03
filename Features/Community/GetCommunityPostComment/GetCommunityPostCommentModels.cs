using IFJournal.API.Features.Community.GetFeed;
using MediatR;

namespace IFJournal.API.Features.Community.GetCommunityPostComment;

public record GetCommunityPostCommentQuery(Guid PostId, int Skip, int Take) : IRequest<GetCommunityPostCommentResponse>;

public record GetCommunityPostCommentResponse(List<PostCommunityCommentDto> Items);

public record PostCommunityCommentDto(
    Guid Id,
    string Content,
    string FullName,
    string? ProfilePhoto,
    DateTime TimeCreation);