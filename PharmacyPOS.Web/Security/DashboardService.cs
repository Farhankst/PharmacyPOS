using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Application.DTOs.Products;
using PharmacyPOS.Application.Interfaces;
using PharmacyPOS.Web.Data;

namespace PharmacyPOS.Web.Security;

public sealed record DashboardSnapshot(int? ProductCount, int? UserCount, int? AvailableUsers, int? RoleCount, IReadOnlyList<ProductDto> Products);

public sealed class DashboardService(AuthenticationStateProvider authenticationState, IServiceScopeFactory scopeFactory)
{
    public async Task<DashboardSnapshot> LoadAsync()
    {
        var principal = (await authenticationState.GetAuthenticationStateAsync()).User;
        if (principal.Identity?.IsAuthenticated != true) throw new UnauthorizedAccessException();
        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var signIn = services.GetRequiredService<SignInManager<ApplicationUser>>();
        var user = await signIn.ValidateSecurityStampAsync(principal);
        if (user == null || await users.IsLockedOutAsync(user)) throw new UnauthorizedAccessException();

        int? products = null, totalUsers = null, available = null, roles = null;
        List<ProductDto> recent = new();
        if ((await services.GetRequiredService<IAuthorizationService>().AuthorizeAsync(principal, AccessPolicies.ProductRead)).Succeeded)
        {
            var query = services.GetRequiredService<IApplicationDbContext>().Products.AsNoTracking().Where(p => p.Active && !p.Archive);
            products = await query.CountAsync();
            recent = await query.OrderByDescending(p => p.Id).Take(5).Select(p => new ProductDto
            { Id = p.Id, Code = p.Code, Name = p.Name, UnitPrice = p.UnitPrice }).ToListAsync();
        }
        if (await users.IsInRoleAsync(user, AppRoles.Admin))
        {
            totalUsers = await users.Users.CountAsync();
            var now = DateTimeOffset.UtcNow;
            available = await users.Users.CountAsync(u => !u.LockoutEnabled || u.LockoutEnd == null || u.LockoutEnd <= now);
            roles = await services.GetRequiredService<RoleManager<IdentityRole>>().Roles.CountAsync();
        }
        return new(products, totalUsers, available, roles, recent);
    }
}
