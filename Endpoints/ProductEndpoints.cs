using ProductApi.Dtos;
using ProductApi.Services;

namespace ProductApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        app.MapGet("/products", async (ProductService service) =>
            Results.Ok(await service.GetAllAsync()));

        app.MapGet("/products/{id:int}", async (int id, ProductService service) =>
        {
            var product = await service.GetByIdAsync(id);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        app.MapPost("/products", async (CreateProductRequest request, ProductService service) =>
        {
            if (!IsValid(request)) return Results.BadRequest();
            var created = await service.AddAsync(request.Name, request.Price);
            return Results.Created($"/products/{created.Id}", created);
        }).RequireAuthorization();

        app.MapPut("/products/{id:int}", async (int id, CreateProductRequest request, ProductService service) =>
        {
            if (!IsValid(request)) return Results.BadRequest();
            var updated = await service.UpdateAsync(id, request.Name, request.Price);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        }).RequireAuthorization();

        app.MapDelete("/products/{id:int}", async (int id, ProductService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization();
    }

    private static bool IsValid(CreateProductRequest request) =>
        !string.IsNullOrWhiteSpace(request.Name) && request.Price > 0;
}