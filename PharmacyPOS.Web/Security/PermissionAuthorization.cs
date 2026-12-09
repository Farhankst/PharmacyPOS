using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using PharmacyPOS.Web.Data;
using System.Security.Claims;

namespace PharmacyPOS.Web.Security;

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;

public sealed class PermissionAuthorization(IServiceScopeFactory scopeFactory)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true) return;
        await using var scope = scopeFactory.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var signIn = scope.ServiceProvider.GetRequiredService<SignInManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var user = await signIn.ValidateSecurityStampAsync(context.User);
        if (user == null || await users.IsLockedOutAsync(user)) return;
        var names = await users.GetRolesAsync(user);
        if (names.Contains(AppRoles.Admin)) { context.Succeed(requirement); return; }

        var granted = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            var role = await roles.FindByNameAsync(name);
            if (role == null) continue;
            foreach (var claim in await roles.GetClaimsAsync(role))
                if (claim.Type == AccessPolicies.ClaimType) granted.Add(claim.Value);
        }
        // Product writes require view permission as well.
        if (granted.Contains(requirement.Permission) && granted.Contains(AccessPolicies.ProductRead))
            context.Succeed(requirement);
    }
}
