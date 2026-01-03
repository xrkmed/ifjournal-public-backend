using MediatR;

namespace IFJournal.API.Features.News.DeleteNews;

public record DeleteNewsCommand(Guid Id) : IRequest<bool>;
