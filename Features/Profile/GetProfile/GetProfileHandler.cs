using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Profile.GetProfile;

public class GetProfileHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<GetProfileQuery, GetProfileResponse>
{
    public async Task<GetProfileResponse> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var targetUserId = request.UserId ?? currentUser.UserId;
        if (targetUserId == null)
            throw new UnauthorizedAccessException();

        var user = await context.Users
            .Include(u => u.Profile)
            .ThenInclude(p => p.Institution)
            .Include(u => u.Profile)
            .ThenInclude(p => p.Campus)
            .Include(u => u.Profile)
            .ThenInclude(p => p.Course)
            .Include(u => u.Profile)
            .ThenInclude(p => p.Interests)
            .ThenInclude(i => i.InterestArea)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == targetUserId, cancellationToken);

        if (user == null || user.Profile == null)
            throw new KeyNotFoundException("Perfil não encontrado.");

        // TODO: Fazer sistema de amigos para ver perfis privados
        if (user.IsPublic == false && user.Id != currentUser.UserId)
            throw new UnauthorizedAccessException();

        // Neste caso, o perfil está suspenso temporariamente
        if (user.IsSuspended && user.SuspendedAt != null && user.SuspendedAt > DateTime.UtcNow)
            throw new UnauthorizedAccessException();

        // Neste caso, o perfil foi deletado temporariamente e ainda pode ser reativado pelo usuário que o criou caso ele tenha sido deletado pelo proprio dono.
        if (user.IsDeleted && user.DeletedAt != null && user.DeletedAt > DateTime.UtcNow)
            throw new UnauthorizedAccessException();

        return new GetProfileResponse(
            user.Id,
            user.FullName,
            user.Profile.PhotoUrl,
            user.Profile.Bio,
            user.Profile.Institution.Name,
            user.Profile.Campus.Name,
            user.Profile.Course.Name,
            user.Profile.Interests.Select(i => new InterestDto(i.InterestArea.Id, i.InterestArea.Name, i.InterestArea.ColorHex)).ToList()
        );
    }
}
