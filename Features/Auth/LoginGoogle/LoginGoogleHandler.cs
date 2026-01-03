using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Security;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Auth.LoginGoogle;

public class LoginGoogleHandler(
    AppDbContext context,
    IGoogleAuthService googleAuth,
    IJwtService jwtService) : IRequestHandler<LoginGoogleCommand, LoginGoogleResponse>
{
    public async Task<LoginGoogleResponse> Handle(LoginGoogleCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate Token
        var payload = await googleAuth.ValidateGoogleToken(request.IdToken);

        // 2. Check if user exists
        var user = await context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .Include(u => u.Profile)
                .ThenInclude(p => p.Institution)
            .Include(u => u.Profile)
                .ThenInclude(p => p.Campus)
            .Include(u => u.Profile)
                .ThenInclude(p => p.Course)
            .FirstOrDefaultAsync(u => u.Email == payload.Email, cancellationToken);

        if (user == null)
        {
            // User not registered. Return info for registration steps.
            return new LoginGoogleResponse(null, false, payload.Email, payload.Subject);
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Usuário inativo.");
        }

        if (user.IsSuspended)
        {
            throw new UnauthorizedAccessException($"Usuário suspenso até a data de {user.SuspendedAt?.ToString("dd/MM/yyyy HH:mm:ss")}, entre em contato com o Centro Acadêmico da sua instituição para mais informações.");
        }

        if (user.IsDeleted)
        {
            throw new UnauthorizedAccessException($"Usuário deletado até a data de {user.DeletedAt?.ToString("dd/MM/yyyy HH:mm:ss")}, entre em contato com o Centro Acadêmico da sua instituição para mais informações.");
        }

        // 3. Gather Policies & Profile
        var policies = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.SystemName)
            .Distinct()
            .ToList();

        // 4. Generate Token
        var token = jwtService.GenerateToken(user, policies);

        UserProfileDto? profileDto = null;
        if (user.Profile != null)
        {
            profileDto = new UserProfileDto(
                user.Id,
                user.Email,
                user.FullName,
                user.Profile.PhotoUrl,
                user.Profile.Bio,
                new SimpleInstitutionDto(user.Profile.Institution.Id, user.Profile.Institution.Name),
                new SimpleCampusDto(user.Profile.Campus.Id, user.Profile.Campus.Name, user.Profile.Campus.InstitutionId),
                new SimpleCourseDto(user.Profile.Course.Id, user.Profile.Course.Name, user.Profile.Course.CampusId)
            );
        }

        return new LoginGoogleResponse(token, true, user.Email, user.GoogleSubjectId, policies, profileDto);
    }
}
