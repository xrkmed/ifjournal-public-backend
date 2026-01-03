using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Community.LikePost;

public class LikePostHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<LikePostCommand, bool>
{
    public async Task<bool> Handle(LikePostCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var existingLike = await context.PostLikes
            .FirstOrDefaultAsync(l => l.CommunityPostId == request.PostId && l.UserId == userId, cancellationToken);

        var post = await context.CommunityPosts.FindAsync([request.PostId], cancellationToken);
        if (post == null) throw new KeyNotFoundException("Post não encontrado.");

        if (existingLike != null)
        {
            context.PostLikes.Remove(existingLike);
            post.LikeCount--;
            await context.SaveChangesAsync(cancellationToken);
            return false; // Action: Unliked
        }

        var like = new PostLike
        {
            CommunityPostId = request.PostId,
            UserId = userId
        };

        context.PostLikes.Add(like);
        post.LikeCount++;
        await context.SaveChangesAsync(cancellationToken);
        return true; // Action: Liked
    }
}
