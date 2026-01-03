using IFJournal.API.Data;
using IFJournal.API.Features.Community.GetFeed;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Community.GetCommunityPost;

public class GetCommunityPostHandler(AppDbContext context, ICurrentUserService currentUser) : IRequestHandler<GetCommunityPostQuery, GetCommunityPostResponse>
{
    public async Task<GetCommunityPostResponse> Handle(GetCommunityPostQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId == null)
            throw new UnauthorizedAccessException();

        var query = await context.CommunityPosts
            .Include(p => p.User)
            .ThenInclude(u => u.Profile)
            .ThenInclude(p => p.Course)
            .Include(p => p.Tags)
            .Include(p => p.Likes)
            .Where(p => p.Id == request.PostId)
            .Select(p => new CommunityPostDto(
                p.Id,
                p.Content,
                p.ImageUrl,
                p.IsAnonymous,
                p.IsAnonymous ? "Anônimo" : p.User.FullName,
                p.IsAnonymous ? null : "photo_placeholder", // Access profile photo if needed via Include(p => p.User.Profile)
                p.User.Profile.Course.Name ?? "Não informado",
                p.TimeCreation,
                p.LikeCount,
                p.CommentCount,
                p.Tags.Select(t => t.Name).ToList(),
                p.CommentsEnabled,
                (p.Likes.Any(x => x.UserId == (Guid)currentUser.UserId) == true) ? "like" : null // userReaction can be set if user context is available
            )).FirstOrDefaultAsync(cancellationToken);

        if (query == null)
            throw new UnauthorizedAccessException("Post not found");

        return new GetCommunityPostResponse(query);
    }
}
