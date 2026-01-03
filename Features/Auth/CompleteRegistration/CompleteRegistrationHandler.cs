using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Security;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Auth.CompleteRegistration;

public class CompleteRegistrationHandler(
    AppDbContext context,
    IGoogleAuthService googleAuth,
    IJwtService jwtService) : IRequestHandler<CompleteRegistrationCommand, CompleteRegistrationResponse>
{
    public async Task<CompleteRegistrationResponse> Handle(CompleteRegistrationCommand request, CancellationToken ct)
    {
        // 1. Validate Google Token
        var payload = await googleAuth.ValidateGoogleToken(request.IdToken);

        // 2. Validate Invite Code (Optimistic Concurrency)
        var invite = await context.InviteCodes
            .FirstOrDefaultAsync(c => c.Code == request.InviteCode, ct);

        if (invite == null)
            throw new ArgumentException("Código de convite inválido.");

        if (payload.Email?.Contains("@aluno.ifsc.edu.br") == false)
            throw new ArgumentException("Email inválido, utilize apenas o e-mail institucional de aluno para se registrar.");

        if (invite.ExpirationDate.HasValue && invite.ExpirationDate < DateTime.UtcNow)
            throw new ArgumentException("Código de convite expirado.");

        if (invite.CurrentUses >= invite.MaxUses)
            throw new ArgumentException("Limite de uso do convite atingido.");

        if (invite.AssociatedInstitutionId != request.InstitutionId)
            throw new ArgumentException("Este convite não é válido para a instituição selecionada.");

        // 3. Create User if not exists
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == payload.Email, ct);
        if (existingUser != null && existingUser.IsActive)
            throw new InvalidOperationException("Usuário já está registrado.");

        User user = existingUser ?? new User
        {
            Id = Guid.NewGuid(),
            Email = payload.Email,
            FullName = payload.Name,
            GoogleSubjectId = payload.Subject,
            IsActive = true
        };

        if (existingUser == null)
        {
            context.Users.Add(user);
        }
        else
        {
            user.IsActive = true;
            user.FullName = payload.Name;
            user.GoogleSubjectId = payload.Subject;
        }

        // 4. Create Profile
        var profile = new UserProfile
        {
            UserId = user.Id,
            InstitutionId = request.InstitutionId,
            CampusId = request.CampusId,
            CourseId = request.CourseId,
            PhotoUrl = payload.Picture
        };
        context.UserProfiles.Add(profile);

        // Link Invite
        user.UsedInviteCodeId = invite.Id;

        // Update Invite Usage
        invite.CurrentUses++;

        // 5. Save with Concurrency Check
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("O limite de uso deste convite foi atingido durante sua tentativa. Tente novamente.");
        }

        // 6. Generate Token
        var token = jwtService.GenerateToken(user, []);

        return new CompleteRegistrationResponse(token, user.Email);
    }
}
