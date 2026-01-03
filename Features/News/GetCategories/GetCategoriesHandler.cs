using IFJournal.API.Data;
using IFJournal.API.Models;
using IFJournal.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.News.GetCategories;

public class GetCategoriesHandler(
    AppDbContext context) : IRequestHandler<GetCategoriesQuery, GetCategoriesResponse>
{
    public async Task<GetCategoriesResponse> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await context.NewsAreas
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new GetCategoriesResponse(categories.Select(c => new CategoryDto(c.Id, c.Name)).ToList());
    }
}
