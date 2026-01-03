using MediatR;

namespace IFJournal.API.Features.Auth.CompleteRegistration;

public record CompleteRegistrationCommand(
    string IdToken,
    string InviteCode,
    int InstitutionId,
    int CampusId,
    int CourseId
) : IRequest<CompleteRegistrationResponse>;

public record CompleteRegistrationResponse(string AccessToken, string Email);
