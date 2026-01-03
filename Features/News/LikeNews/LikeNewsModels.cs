using MediatR;

namespace IFJournal.API.Features.News.LikeNews;

public record LikeNewsCommand(Guid NewsId) : IRequest<bool>;
