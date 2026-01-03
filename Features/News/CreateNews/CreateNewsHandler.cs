using IFJournal.API.Data;
using IFJournal.API.Models;
using MediatR;

namespace IFJournal.API.Features.News.CreateNews;

public class CreateNewsHandler(AppDbContext context) : IRequestHandler<CreateNewsCommand, CreateNewsResponse>
{
    public async Task<CreateNewsResponse> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
    {
        var news = new NewsArticle
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Content = request.Content,
            NewsAreaId = request.NewsAreaId,
            IsGlobal = request.IsGlobal,
            ViewCount = 0
            // AuditingInterceptor will fill creation info
        };

        context.NewsArticles.Add(news);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateNewsResponse(news.Id, news.Title);
    }
}
