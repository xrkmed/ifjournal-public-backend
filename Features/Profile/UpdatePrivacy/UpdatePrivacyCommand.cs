using MediatR;

namespace IFJournal.API.Features.Profile.UpdatePrivacy;

public record UpdatePrivacyCommand(
    bool IsPrivate
) : IRequest<bool>;
