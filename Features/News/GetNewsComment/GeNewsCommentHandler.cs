using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.GetNewsComment;

public class GetNewsCommentHandler(AppDbContext context, ICurrentUserService currentUser) : IRequestHandler<GetNewsCommentQuery, GetNewsCommentResponse>
{
    public async Task<GetNewsCommentResponse> Handle(GetNewsCommentQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId == null)
            throw new UnauthorizedAccessException();

        var query = await context.NewsComments
            .Where(p => p.NewsArticleId == request.NewsId)
            .Include(p => p.UserCreation)
            .ThenInclude(p => p.Profile)
            .OrderBy(p => p.TimeCreation)
            .Where(p => p.UserCreation != null && p.UserCreation.Profile != null)
            .Skip(request.Skip)
            .Take(request.Take)
            .Select(p => new NewsCommentDto(
                p.Id,
                p.Content,
                p.UserCreation!.FullName,
                p.UserCreation!.Profile!.PhotoUrl,
                p.TimeCreation
            )).ToListAsync(cancellationToken);

        return new GetNewsCommentResponse(query);
    }
}
