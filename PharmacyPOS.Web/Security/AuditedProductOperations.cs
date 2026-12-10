using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Application.DTOs.Products;
using PharmacyPOS.Application.Interfaces;
using ProductDb = PharmacyPOS.Infrastructure.Data.ApplicationDbContext;
namespace PharmacyPOS.Web.Security;
public sealed class AuditedProductOperations(ProductDb db, IProductService products, BusinessAuditContext auditContext)
{
    public async Task<ProductDto> CreateAsync(CreateProductDto model, AuditActor actor)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        SetActor(actor);
        var result = await products.CreateAsync(model);
        await AuditWriter.AppendAsync(db, actor, "Change", "Product", "Create", "Success",
            result.Id.ToString(), after: Snapshot(result));
        await tx.CommitAsync();
        return result;
    }
    public async Task<ProductDto?> UpdateAsync(int id, CreateProductDto model, AuditActor actor)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var before = await products.GetByIdAsync(id);
        if (before == null) return null;
        SetActor(actor);
        var result = await products.UpdateAsync(id, model);
        if (result == null) return null;
        await AuditWriter.AppendAsync(db, actor, "Change", "Product", "Update", "Success",
            id.ToString(), Snapshot(before), Snapshot(result));
        await tx.CommitAsync();
        return result;
    }
    private void SetActor(AuditActor actor)
    {
        if (string.IsNullOrWhiteSpace(actor.UserId) || string.IsNullOrWhiteSpace(actor.UserName))
            throw new UnauthorizedAccessException("Authenticated audit actor is required.");
        auditContext.Set(actor.UserName, actor.IpAddress, BangladeshTime.Now);
    }
    private static object Snapshot(ProductDto p) => new { p.Code, p.Name, p.UnitPrice };
}
