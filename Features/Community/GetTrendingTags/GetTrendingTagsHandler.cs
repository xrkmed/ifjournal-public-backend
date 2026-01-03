using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.Caching.Memory;

namespace IFJournal.API.Features.Community.GetTrendingTags;

public class GetTrendingTagsHandler(
    AppDbContext context,
    IMemoryCache cache) : IRequestHandler<GetTrendingTagsQuery, GetTrendingTagsResponse>
{
    private const string CacheKey = "TrendingTags";

    public async Task<GetTrendingTagsResponse> Handle(GetTrendingTagsQuery request, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(CacheKey, out GetTrendingTagsResponse? cachedResponse) && cachedResponse != null)
        {
            return cachedResponse;
        }

        var tags = await context.PostTags
            .AsNoTracking()
            .Select(t => new
            {
                t.Id,
                t.Name,
                UsageCount = t.Posts.Count(p => p.TimeCreation >= DateTime.UtcNow.AddDays(-7))
            })
            .OrderByDescending(t => t.UsageCount)
            .ThenBy(t => t.Name)
            .Take(10)
            .Select(t => new TagDto(t.Id, t.Name))
            .ToListAsync(cancellationToken);

        var response = new GetTrendingTagsResponse(tags);

        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(1));

        cache.Set(CacheKey, response, cacheOptions);

        return response;
    }
}
