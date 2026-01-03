using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.LikeNews;

public class LikeNewsHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<LikeNewsCommand, bool>
{
    public async Task<bool> Handle(LikeNewsCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var existingLike = await context.NewsLikes
            .FirstOrDefaultAsync(l => l.NewsArticleId == request.NewsId && l.UserId == userId, cancellationToken);

        if (existingLike != null)
        {
            context.NewsLikes.Remove(existingLike);
            await context.SaveChangesAsync(cancellationToken);
            return false; // Action: Unliked
        }

        var like = new NewsLike
        {
            NewsArticleId = request.NewsId,
            UserId = userId
        };

        context.NewsLikes.Add(like);
        await context.SaveChangesAsync(cancellationToken);
        return true; // Action: Liked
    }
}
