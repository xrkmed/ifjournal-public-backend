using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Community.GetFeed;

public class GetCommunityFeedHandler(AppDbContext context, ICurrentUserService currentUser) : IRequestHandler<GetCommunityFeedQuery, GetCommunityFeedResponse>
{
    public async Task<GetCommunityFeedResponse> Handle(GetCommunityFeedQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId == null)
            throw new UnauthorizedAccessException();

        var query = context.CommunityPosts
            .Include(p => p.User)
            .ThenInclude(u => u.Profile)
            .ThenInclude(p => p.Course)
            .Include(p => p.Tags)
            .Include(p => p.Likes)
            .AsNoTracking();

        // 1. Database Filters (Date & Tags)

        // Date Range
        if (!string.IsNullOrEmpty(request.DateRange) && request.DateRange != "all")
        {
            var now = DateTime.UtcNow;
            var cutoff = request.DateRange switch
            {
                "today" => now.Date,
                "week" => now.AddDays(-7),
                "month" => now.AddDays(-30),
                _ => DateTime.MinValue
            };

            if (cutoff != DateTime.MinValue)
            {
                query = query.Where(p => p.TimeCreation >= cutoff);
            }
        }

        // Tags
        if (request.Tags != null && !string.IsNullOrEmpty(request.Tags))
        {
            List<string> tagsList = request.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            query = query.Where(p => p.Tags.Any(t => tagsList.Contains(t.Name)));
        }

        // 2. Search & Sorting Strategy
        bool isSearch = !string.IsNullOrWhiteSpace(request.Search);
        List<CommunityPostDto> finalItems;
        int absoluteTotal = 0;

        if (isSearch)
        {
            // IN-MEMORY SEARCH (Hybrid approach)
            // Fetch potential candidates (up to a safe limit, e.g. 100 latest posts matching other filters)
            var candidates = await query
                .OrderByDescending(p => p.TimeCreation)
                .Take(100)
                .Select(p => new
                {
                    Post = p,
                    UserFullName = p.User.FullName,
                    TagsNames = p.Tags.Select(t => t.Name).ToList(),
                    UserLiked = p.Likes.Any(x => x.UserId == (Guid)currentUser.UserId)
                })
                .ToListAsync(cancellationToken);

            var searchTerm = request.Search!;

            // Fuzzy Scoring
            var scored = candidates.Select(c =>
            {
                int scoreContent = FuzzySharp.Fuzz.PartialTokenSortRatio(c.Post.Content, searchTerm);
                int scoreAuthor = c.Post.IsAnonymous ? 0 : FuzzySharp.Fuzz.PartialRatio(c.UserFullName, searchTerm);

                return new
                {
                    Data = c,
                    Score = Math.Max(scoreContent, scoreAuthor)
                };
            })
            .Where(x => x.Score > 60) // Threshold
            .ToList();

            absoluteTotal = scored.Count;

            // Sorting In-Memory
            IEnumerable<dynamic> sortedList = scored;

            if (request.SortBy == "likes")
            {
                sortedList = scored.OrderByDescending(x => x.Data.Post.LikeCount);
            }
            else if (request.SortBy == "trending")
            {
                var weekAgo = DateTime.UtcNow.AddDays(-7);
                sortedList = scored.OrderByDescending(x => x.Data.Post.Likes.Count(l => l.TimeCreation >= weekAgo));
            }
            else // "recent" or null/default
            {
                // If user didn't specify sort, use Relevance (Score)
                // If user specified "recent", use TimeCreation
                if (string.IsNullOrEmpty(request.SortBy))
                    sortedList = scored.OrderByDescending(x => x.Score);
                else
                    sortedList = scored.OrderByDescending(x => x.Data.Post.TimeCreation);
            }

            // Pagination In-Memory
            finalItems = sortedList
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select<dynamic, CommunityPostDto>(x => MapToDto(x.Data.Post, x.Data.UserFullName, x.Data.TagsNames, x.Data.UserLiked))
                .ToList();
        }
        else
        {
            // DATABASE SORTING & PAGINATION (No Search)

            // Sorting
            if (request.SortBy == "likes")
            {
                query = query.OrderByDescending(p => p.LikeCount);
            }
            else if (request.SortBy == "trending")
            {
                var weekAgo = DateTime.UtcNow.AddDays(-7);
                query = query.OrderByDescending(p => p.Likes.Count(l => l.TimeCreation >= weekAgo));
            }
            else
            {
                // Default: Recent
                query = query.OrderByDescending(p => p.TimeCreation);
            }

            absoluteTotal = await query.CountAsync(cancellationToken);

            // Pagination
            var pagedData = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new
                {
                    Post = p,
                    UserFullName = p.User.FullName,
                    TagsNames = p.Tags.Select(t => t.Name).ToList(),
                    UserLiked = p.Likes.Any(x => x.UserId == (Guid)currentUser.UserId)
                })
                .ToListAsync(cancellationToken);

            finalItems = pagedData
                .Select(x => MapToDto(x.Post, x.UserFullName, x.TagsNames, x.UserLiked))
                .ToList();
        }

        return new GetCommunityFeedResponse(finalItems, absoluteTotal, request.Page, request.PageSize);
    }

    private static CommunityPostDto MapToDto(CommunityPost p, string userFullName, List<string> tags, bool userLiked)
    {
        return new CommunityPostDto(
            p.Id,
            p.Content,
            p.ImageUrl,
            p.IsAnonymous,
            p.IsAnonymous ? "Anônimo" : userFullName,
            p.IsAnonymous ? null : "photo_placeholder",
            p.User!.Profile!.Course?.Name ?? "Não informado",
            p.TimeCreation,
            p.LikeCount,
            p.CommentCount,
            tags,
            p.CommentsEnabled,
            userLiked ? "like" : null
        );
    }
}
