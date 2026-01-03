using IFJournal.API.Data;
using IFJournal.API.Features.Community.GetFeed;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Community.GetCommunityPostComment;

public class GetCommunityPostCommentHandler(AppDbContext context, ICurrentUserService currentUser) : IRequestHandler<GetCommunityPostCommentQuery, GetCommunityPostCommentResponse>
{
    public async Task<GetCommunityPostCommentResponse> Handle(GetCommunityPostCommentQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId == null)
            throw new UnauthorizedAccessException();

        var query = await context.CommunityComments
            .Include(p => p.UserCreation)
            .ThenInclude(p => p.Profile)
            .Include(p => p.CommunityPost)
            .Where(p => p.CommunityPostId == request.PostId && p.CommunityPost.CommentsEnabled == true && p.UserCreation != null && p.UserCreation.Profile != null)
            .OrderByDescending(p => p.TimeCreation)
            .Skip(request.Skip)
            .Take(request.Take)
            .Select(p => new PostCommunityCommentDto(
                p.Id,
                p.Content,
                p.UserCreation.FullName,
                p.UserCreation.Profile!.PhotoUrl,
                p.TimeCreation
            )).ToListAsync(cancellationToken);

        return new GetCommunityPostCommentResponse(query);
    }
}
