using System.Security.Claims;
using IFJournal.API.Data;
using IFJournal.API.Infrastructure.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Auth.RefreshToken;

public class RefreshTokenHandler(
    AppDbContext context,
    IJwtService jwtService) : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var principal = jwtService.GetPrincipalFromExpiredToken(request.AccessToken);
        var email = principal.Identity?.Name ?? principal.FindFirst(ClaimTypes.Email)?.Value;

        if (email == null)
            throw new UnauthorizedAccessException("Token inválido."); // RFC 7807 handler converts to 403/401

        var user = await context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh Token inválido ou expirado.");
        }

        var policies = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.SystemName)
            .Distinct()
            .ToList();

        var newAccessToken = jwtService.GenerateToken(user, policies);
        var newRefreshToken = jwtService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // Configurable

        await context.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponse(newAccessToken, newRefreshToken);
    }
}
