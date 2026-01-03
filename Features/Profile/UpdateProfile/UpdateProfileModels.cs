using MediatR;

namespace IFJournal.API.Features.Profile.UpdateProfile;

public record UpdateProfileCommand(
    string? Bio,
    List<int> InterestIds
) : IRequest<bool>;
