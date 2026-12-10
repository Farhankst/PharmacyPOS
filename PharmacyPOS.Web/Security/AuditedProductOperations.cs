using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Application.DTOs.Products;
using PharmacyPOS.Application.Interfaces;
using ProductDb = PharmacyPOS.Infrastructure.Data.ApplicationDbContext;
namespace PharmacyPOS.Web.Security;
public sealed class AuditedProductOperations(ProductDb db, IProductService products)
{
    public async Task<ProductDto> CreateAsync(CreateProductDto model, AuditActor actor)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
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
        var result = await products.UpdateAsync(id, model);
        if (result == null) return null;
        await AuditWriter.AppendAsync(db, actor, "Change", "Product", "Update", "Success",
            id.ToString(), Snapshot(before), Snapshot(result));
        await tx.CommitAsync();
        return result;
    }
    private static object Snapshot(ProductDto p) => new { p.Code, p.Name, p.UnitPrice };
}
