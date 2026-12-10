using PharmacyPOS.Application.DTOs.Products;
using PharmacyPOS.Application.Interfaces;
using PharmacyPOS.Web.Security;

namespace PharmacyPOS.Web.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products").RequireAuthorization(AccessPolicies.ProductRead);

        // Get All Products
        group.MapGet("/", async (IProductService service, HttpContext context, AuditWriter audit) =>
        {
            var products = await service.GetAllAsync();

            await audit.ActivityAsync(AuditActor.From(context.User, context, "API"),
                "Product", "ViewList", detail: "Product list retrieved");
            return Results.Ok(products);
        });

        // Get Product By Id
        group.MapGet("/{id:int}", async (
            int id,
            IProductService service, HttpContext context, AuditWriter audit) =>
        {
            var product = await service.GetByIdAsync(id);

            if (product == null)
                return Results.NotFound();

            await audit.ActivityAsync(AuditActor.From(context.User, context, "API"),
                "Product", "ViewRecord", id.ToString(), "Product record retrieved");
            return Results.Ok(product);
        });

        // Update Product
        group.MapPut("/{id:int}", async (
            int id,
            CreateProductDto model,
            HttpContext context,
            AuditedProductOperations service) =>
        {
            try
            {
                var product = await service.UpdateAsync(id, model, AuditActor.From(context.User, context, "API"));
                return product == null ? Results.NotFound() : Results.Ok(product);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(ex.Message);
            }
        }).RequireAuthorization(AccessPolicies.ProductEdit);

        // Create Product
        group.MapPost("/", async (
            CreateProductDto model,
            HttpContext context,
            AuditedProductOperations service) =>
        {
            var product = await service.CreateAsync(model, AuditActor.From(context.User, context, "API"));

            return Results.Created(
                $"/api/products/{product.Id}",
                product
            );
        }).RequireAuthorization(AccessPolicies.ProductCreate);
    }
}