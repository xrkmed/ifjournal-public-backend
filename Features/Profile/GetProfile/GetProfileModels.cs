using MediatR;

namespace IFJournal.API.Features.Profile.GetProfile;

public record GetProfileQuery(Guid? UserId = null) : IRequest<GetProfileResponse>;

public record GetProfileResponse(
    Guid UserId,
    string FullName,
    string? PhotoUrl,
    string? Bio,
    string InstitutionName,
    string CampusName,
    string CourseName,
    List<InterestDto> Interests
);

public record InterestDto(int Id, string Name, string HexColor);
