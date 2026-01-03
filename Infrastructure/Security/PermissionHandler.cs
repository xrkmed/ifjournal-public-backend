using Microsoft.AspNetCore.Authorization;

namespace IFJournal.API.Infrastructure.Security;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        // Check if user has the permission claim
        // In JwtService we should add "permissions" claim or load them here from DB/Cache
        // For simplicity, we assume generic claim or "Permission" claim type
        // This logic depends on how we put claims in the token.

        if (context.User.HasClaim(c => c.Type == "permissions" && c.Value == requirement.Permission))
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}
