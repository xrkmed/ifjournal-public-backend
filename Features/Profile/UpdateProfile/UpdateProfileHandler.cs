using IFJournal.API.Data;
using IFJournal.API.Services;
using IFJournal.API.Infrastructure.Services;
using IFJournal.API.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Profile.UpdateProfile;

public class UpdateProfileHandler(
    AppDbContext context,
    ICurrentUserService currentUser) : IRequestHandler<UpdateProfileCommand, bool>
{
    public async Task<bool> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException();

        var profile = await context.UserProfiles
            .Include(p => p.Interests)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile == null)
            throw new KeyNotFoundException("Perfil não encontrado.");

        // Update Fields
        // Bio can be null
        profile.Bio = request.Bio;

        // Update Interests
        // For simplicity, remove all and re-add.
        // Optimization: Verify IDs match changes

        context.UserInterests.RemoveRange(profile.Interests);

        foreach (var interestId in request.InterestIds)
        {
            profile.Interests.Add(new UserInterest
            {
                UserProfileId = profile.UserId,
                InterestAreaId = interestId
            });
        }

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
