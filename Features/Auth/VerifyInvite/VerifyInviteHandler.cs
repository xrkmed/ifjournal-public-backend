using System.Security.Claims;
using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Security;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Auth.VerifyInvite;

public class VerifyInviteHandler(
    AppDbContext context,
    IGoogleAuthService googleAuth) : IRequestHandler<VerifyInviteCommand, VerifyInviteResponse>
{
    public async Task<VerifyInviteResponse> Handle(VerifyInviteCommand request, CancellationToken cancellationToken)
    {
        var payload = await googleAuth.ValidateGoogleToken(request.IdToken);
        var email = payload.Email;

        if (email == null)
            throw new UnauthorizedAccessException("Token inválido."); // RFC 7807 handler converts to 403/401

        var inviteCode = await context.InviteCodes
            .FirstOrDefaultAsync(ic => ic.Code == request.InviteCode, cancellationToken);

        if (inviteCode == null)
            throw new UnauthorizedAccessException("Código de convite inválido."); // RFC 7807 handler converts to 403/401

        if (inviteCode.CurrentUses >= inviteCode.MaxUses)
            throw new UnauthorizedAccessException("Código de convite já atingiu o seu limite de usos."); // RFC 7807 handler converts to 403/401

        if (inviteCode.ExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Código de convite expirado."); // RFC 7807 handler converts to 403/401

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user != null)
        {
            throw new UnauthorizedAccessException("Usuário já cadastrado, efetue o login normalmente."); // RFC 7807 handler converts to 403/401
        }

        var instituition = await context.Institutions
            .Include(i => i.Campuses)
            .ThenInclude(c => c.Courses)
            .Where(i => i.Id == inviteCode.AssociatedInstitutionId)
            .FirstOrDefaultAsync(cancellationToken);

        if (instituition == null)
            throw new UnauthorizedAccessException("Instituição inválida, contate a administração para mais detalhes."); // RFC 7807 handler converts to 403/401

        var campuses = instituition.Campuses.Select(c => new SimpleCampusDto(c.Id, c.Name, c.InstitutionId)).ToList();
        var courses = instituition.Campuses.SelectMany(c => c.Courses.Select(cc => new SimpleCourseDto(cc.Id, cc.Name, cc.CampusId))).ToList();

        return new VerifyInviteResponse(new SimpleInstitutionDto(instituition.Id, instituition.Name), campuses, courses);
    }
}
