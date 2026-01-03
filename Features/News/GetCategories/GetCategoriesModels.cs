using MediatR;

namespace IFJournal.API.Features.News.GetCategories;

public record GetCategoriesQuery() : IRequest<GetCategoriesResponse>;

public record GetCategoriesResponse(List<CategoryDto> Items);

public record CategoryDto(
    int Id,
    string Name);
