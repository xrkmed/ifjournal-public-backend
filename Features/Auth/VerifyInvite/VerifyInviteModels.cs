using IFJournal.API.Models;
using MediatR;

namespace IFJournal.API.Features.Auth.VerifyInvite;

public record VerifyInviteCommand(string InviteCode, string IdToken) : IRequest<VerifyInviteResponse>;

public record VerifyInviteResponse(SimpleInstitutionDto? Institution, List<SimpleCampusDto>? Campuses, List<SimpleCourseDto>? Courses);