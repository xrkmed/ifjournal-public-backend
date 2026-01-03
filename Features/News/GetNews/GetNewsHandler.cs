using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.GetNews;

public class GetNewsHandler(
    AppDbContext context,
    ICurrentUserService currentUserService) : IRequestHandler<GetNewsQuery, GetNewsResponse>
{
    public async Task<GetNewsResponse> Handle(GetNewsQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .Include(u => u.Profile)
                .ThenInclude(p => p.Campus)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserService.UserId, cancellationToken);

        if (user == null)
            throw new UnauthorizedAccessException("Usuário não encontrado.");

        if (user.Profile == null)
            throw new UnauthorizedAccessException("Usuário sem perfil.");

        var query = await context.NewsArticles
            .Include(n => n.NewsArea)
            .Include(n => n.Likes)
            .Include(n => n.Comments)
            .Include(n => n.UserCreation)
                .ThenInclude(uc => uc.Profile)
            .Include(n => n.Campus)
            .Include(n => n.UserModification)
                .ThenInclude(um => um.Profile)
            .Where(n => n.Id == request.Id && (n.IsGlobal || n.CampusId == user.Profile!.CampusId) && !n.IsDeleted)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (query == null)
            throw new UnauthorizedAccessException("Notícia não encontrada ou acesso negada.");

        if(query.UserCreation == null || query.UserCreation.Profile == null)
            throw new InvalidOperationException("Autor da notícia não encontrado ou sem perfil.");

        return new GetNewsResponse(new NewsDetailDto(
            query.Id,
            query.Title,
            query.Content,
            query.TimeCreation,
            query.ViewCount,
            query.Campus != null ? query.Campus.Name : "Global",
            query.UserCreation!.FullName,
            query.UserCreation!.Profile!.PhotoUrl ?? "placeholder",
            query.NewsArea!.Name,
            query.NewsArea!.Id,
            query.Likes.Count,
            query.Comments.Count,
            query.IsGlobal,
            query.Likes.Any(l => l.UserId == currentUserService.UserId) ? "like" : ""
        ));
    }
}
