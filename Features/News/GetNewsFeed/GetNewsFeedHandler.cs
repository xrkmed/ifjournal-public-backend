using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FuzzySharp;

namespace IFJournal.API.Features.News.GetNewsFeed;

public class GetNewsFeedHandler(
    AppDbContext context,
    ICurrentUserService currentUserService) : IRequestHandler<GetNewsFeedQuery, GetNewsFeedResponse>
{
    public async Task<GetNewsFeedResponse> Handle(GetNewsFeedQuery request, CancellationToken cancellationToken)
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

        var query = context.NewsArticles
            .Include(n => n.NewsArea)
            .Include(n => n.Likes)
            .Include(n => n.Comments)
            .Include(n => n.UserCreation)
                .ThenInclude(uc => uc.Profile)
            .Include(n => n.Campus)
            .Include(n => n.UserModification)
                .ThenInclude(um => um.Profile)
            .Where(n => !n.IsDeleted)
            .AsNoTracking()
            .AsQueryable();

        // 1. Base Visibility & "OrderBy" specialized filters
        // Default visibility: Global OR User's Campus
        // "foryou": Only User's Campus
        // "all" (or others): Global OR User's Campus
        if (request.OrderBy == "foryou")
        {
            query = query.Where(n => n.CampusId == user.Profile!.CampusId);
        }
        else
        {
            query = query.Where(n => n.IsGlobal || n.CampusId == user.Profile!.CampusId);
        }

        // 2. Category Filter (String match)
        if (!string.IsNullOrEmpty(request.Category) && request.Category.ToLower() != "all")
        {
            var cat = request.Category.ToLower();
            query = query.Where(n => n.NewsArea.Id.ToString().Equals(cat));
        }

        // 3. Date Range
        if (!string.IsNullOrEmpty(request.DateRange))
        {
            var now = DateTime.UtcNow.AddHours(-3); // Assuming TimeCreation is UTC or consistent
            var today = now.Date;
            switch (request.DateRange.ToLower())
            {
                case "today":
                    query = query.Where(n => n.TimeCreation >= today);
                    break;
                case "week":
                    var weekAgo = today.AddDays(-7);
                    query = query.Where(n => n.TimeCreation >= weekAgo);
                    break;
                case "month":
                    var monthAgo = today.AddMonths(-1);
                    query = query.Where(n => n.TimeCreation >= monthAgo);
                    break;
                case "all":
                default:
                    // No date filter
                    break;
            }
        }

        // 5. Search & Sorting
        // If Search is provided, we must bring data to memory to perform Fuzzy logic
        var search = request.Search?.Trim();
        List<NewsFeedItemDto> finalItems;
        int totalCount = 0;

        if (!string.IsNullOrEmpty(search))
        {
            // Fetch potential candidates to memory (careful with large datasets, but filters above help)
            var candidates = await query.ToListAsync(cancellationToken);

            // Fuzzy Scoring
            var scored = candidates
                .Select(n => new
                {
                    Article = n,
                    Score = Fuzz.PartialTokenSortRatio(search, n.Title + " " + n.Content)
                })
                .Where(x => x.Score > 50) // Threshold can be adjusted
                .OrderByDescending(x => x.Score) // Best match first
                .ToList();

            totalCount = scored.Count;

            finalItems = scored
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => MapToDto(x.Article, currentUserService.UserId))
                .ToList();
        }
        else
        {
            // Standard Database Sorting
            switch (request.OrderBy?.ToLower())
            {
                case "trending":
                    query = query.OrderByDescending(n => n.Likes.Count).ThenByDescending(n => n.TimeCreation);
                    break;
                case "latest":
                case "foryou": // foryou usually implies latest in that scope
                case "all":
                default:
                    query = query.OrderByDescending(n => n.TimeCreation);
                    break;
            }

            totalCount = await query.CountAsync(cancellationToken);

            finalItems = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(n => new NewsFeedItemDto(
                    n.Id,
                    n.Title,
                    n.Content.Length > 150 ? n.Content.Substring(0, 150) + "..." : n.Content,
                    n.NewsArea.Name,
                    n.TimeCreation,
                    n.ViewCount,
                    n.Campus != null ? n.Campus.Name : "Global",
                    n.Likes.Count,
                    n.Comments.Count,
                    n.IsGlobal,
                    n.Likes.Any(l => l.UserId == currentUserService.UserId) ? "like" : ""
                ))
                .ToListAsync(cancellationToken);
        }

        return new GetNewsFeedResponse(finalItems, totalCount, request.Page, request.PageSize);
    }

    private static NewsFeedItemDto MapToDto(NewsArticle n, Guid? currentUserId)
    {
        return new NewsFeedItemDto(
            n.Id,
            n.Title,
            n.Content.Length > 150 ? n.Content.Substring(0, 150) + "..." : n.Content,
            n.NewsArea.Name,
            n.TimeCreation,
            n.ViewCount,
            n.Campus != null ? n.Campus.Name : "Global",
            n.Likes.Count,
            n.Comments.Count,
            n.IsGlobal,
            n.Likes.Any(l => l.UserId == currentUserId) ? "like" : ""
        );
    }
}
