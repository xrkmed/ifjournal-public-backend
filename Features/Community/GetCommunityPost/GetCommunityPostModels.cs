using IFJournal.API.Features.Community.GetFeed;
using MediatR;

namespace IFJournal.API.Features.Community.GetCommunityPost;

public record GetCommunityPostQuery(Guid PostId) : IRequest<GetCommunityPostResponse>;

public record GetCommunityPostResponse(CommunityPostDto Item);
