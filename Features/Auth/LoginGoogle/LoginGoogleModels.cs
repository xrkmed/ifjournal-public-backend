using IFJournal.API.Models;
using MediatR;

namespace IFJournal.API.Features.Auth.LoginGoogle;

public record LoginGoogleCommand(string IdToken) : IRequest<LoginGoogleResponse>;

public record LoginGoogleResponse(string? AccessToken, bool IsRegistered, string? Email, string? GoogleSubjectId, List<string> Policies = null!, UserProfileDto? Profile = null);

public record UserProfileDto(Guid Id, string Email, string FullName, string? PhotoUrl, string? Bio, SimpleInstitutionDto Institution, SimpleCampusDto Campus, SimpleCourseDto Course);
