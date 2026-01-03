using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Profile.UpdatePrivacy;

public class UpdatePrivacyHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<UpdatePrivacyCommand, bool>
{
    public async Task<bool> Handle(UpdatePrivacyCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var profile = await context.Users
            .FirstOrDefaultAsync(p => p.Id == userId, cancellationToken);

        if (profile == null)
            throw new KeyNotFoundException("Perfil não encontrado.");

        if (profile.IsSuspended || profile.IsDeleted)
            throw new UnauthorizedAccessException("Perfil suspenso ou excluído.");

        profile.IsPublic = !request.IsPrivate;
        context.Users.Update(profile);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
