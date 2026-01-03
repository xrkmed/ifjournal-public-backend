using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.CreateNewsComment;

public class CreateNewsCommentHandler(AppDbContext context, ICurrentUserService currentUserService) : IRequestHandler<CreateNewsCommentCommand, CreateNewsCommentResponse>
{
    public async Task<CreateNewsCommentResponse> Handle(CreateNewsCommentCommand request, CancellationToken cancellationToken)
    {
        var user = await context
            .Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == currentUserService.UserId, cancellationToken);

        if (user == null)
        {
            throw new Exception("User not found");
        }

        var news = new NewsComment
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            NewsArticleId = request.NewsArticleId,
            // AuditingInterceptor will fill creation info
        };

        context.NewsComments.Add(news);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateNewsCommentResponse(news.Id);
    }
}
