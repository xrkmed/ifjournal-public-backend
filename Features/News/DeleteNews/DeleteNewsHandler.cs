using IFJournal.API.Data;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.DeleteNews;

public class DeleteNewsHandler(AppDbContext context, ICurrentUserService currentUser) : IRequestHandler<DeleteNewsCommand, bool>
{
    public async Task<bool> Handle(DeleteNewsCommand request, CancellationToken cancellationToken)
    {
        if(currentUser == null || currentUser.UserId == null)
            throw new UnauthorizedAccessException("Usuário não autenticado.");

        var news = await context.NewsArticles.FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);
        if (news == null)
            throw new KeyNotFoundException($"Notícia com ID {request.Id} não encontrada.");

        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == currentUser.UserId && u.IsActive, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException($"Usuário com ID {currentUser.UserId} não encontrado.");

        news.IsDeleted = true;
        news.TimeDeletion = DateTime.UtcNow;
        news.UserIdDeletion = user.Id;

        context.NewsArticles.Update(news);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
