using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authorization;
using PharmacyPOS.Application.DTOs.Products;
using PharmacyPOS.Application.Interfaces;
using PharmacyPOS.Web.Data;

namespace PharmacyPOS.Web.Security;

// Interactive Server calls stay server-side; do not forward cookies through a loopback HttpClient.
// Each operation gets a fresh scope and rechecks the live user, security stamp and role.
public sealed class AuthorizedProductService(
    AuthenticationStateProvider authenticationState, IServiceScopeFactory scopeFactory)
{
    private async Task<T> ExecuteAsync<T>(string permission, Func<IProductService, Task<T>> action)
    {
        var principal = (await authenticationState.GetAuthenticationStateAsync()).User;
        if (principal.Identity?.IsAuthenticated != true)
            throw new UnauthorizedAccessException();

        await using var scope = scopeFactory.CreateAsyncScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        if (!(await authorization.AuthorizeAsync(principal, permission)).Succeeded)
            throw new UnauthorizedAccessException();

        return await action(scope.ServiceProvider.GetRequiredService<IProductService>());
    }

    public Task<List<ProductDto>> GetAllAsync() => ExecuteAsync(AccessPolicies.ProductRead, s => s.GetAllAsync());
    public Task<ProductDto?> GetByIdAsync(int id) => ExecuteAsync(AccessPolicies.ProductRead, s => s.GetByIdAsync(id));
    public Task<ProductDto> CreateAsync(CreateProductDto model) => ExecuteAsync(AccessPolicies.ProductCreate, s => s.CreateAsync(model));
    public Task<ProductDto?> UpdateAsync(int id, CreateProductDto model) => ExecuteAsync(AccessPolicies.ProductEdit, s => s.UpdateAsync(id, model));
}
