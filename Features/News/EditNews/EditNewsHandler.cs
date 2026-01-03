using IFJournal.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.EditNews;

public class EditNewsHandler(AppDbContext context) : IRequestHandler<EditNewsCommand, EditNewsResponse>
{
    public async Task<EditNewsResponse> Handle(EditNewsCommand request, CancellationToken cancellationToken)
    {
        var news = await context.NewsArticles.FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

        if (news == null)
            throw new KeyNotFoundException($"Notícia com ID {request.Id} não encontrada.");

        news.Title = request.Title;
        news.Content = request.Content;
        news.NewsAreaId = request.NewsAreaId;

        context.NewsArticles.Update(news);
        await context.SaveChangesAsync(cancellationToken);

        return new EditNewsResponse(news.Id);
    }
}
