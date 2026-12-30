using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AddSingleton ကနေ AddScoped ပြောင်းလိုက်တာ။ 
// DbContext က request တစ်ခုချင်းအတွက် အသစ်ဆောက်ရတယ်၊ 
// singleton service က အဲဒါကို ကိုင်ထားလို့ မရဘူး။
// Singleton = app စတည်းက တစ်ခုဆောက်၊ app ပိတ်တဲ့အထိ အဲဒီတစ်ခုပဲ သုံး
// Scoped = request တစ်ခုဝင်တိုင်း အသစ်ဆောက်၊ request ပြီးရင် ပျက်
// DbContext က scoped မို့ သူ့ကို ကိုင်တဲ့ ProductService လည်း scoped ဖြစ်ရတယ်။ 
// Singleton က ကိုင်ထားရင် request တွေရဲ့ data အချင်းချင်း ရောကုန်မယ်။
builder.Services.AddScoped<ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

Func<CreateProductRequest, bool> isValid = request =>
    !string.IsNullOrWhiteSpace(request.Name) && request.Price > 0;

app.MapGet("/products", async (ProductService service) =>
    Results.Ok(await service.GetAllAsync()));

app.MapGet("/products/{id:int}", async (int id, ProductService service) =>
{
    var product = await service.GetByIdAsync(id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", async (CreateProductRequest request, ProductService service) =>
{
    if (!isValid(request)) return Results.BadRequest();
    var created = await service.AddAsync(request.Name, request.Price);
    return Results.Created($"/products/{created.Id}", created);
});

app.MapPut("/products/{id:int}", async (int id, CreateProductRequest request, ProductService service) =>
{
    if (!isValid(request)) return Results.BadRequest();
    var updated = await service.UpdateAsync(id, request.Name, request.Price);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
});

app.MapDelete("/products/{id:int}", async (int id, ProductService service) =>
{
    var deleted = await service.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();

record CreateProductRequest(string Name, decimal Price);

class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}

class ProductService(AppDbContext db)
{
    public async Task<List<Product>> GetAllAsync() =>
        await db.Products.OrderBy(p => p.Id).ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await db.Products.FindAsync(id);

    public async Task<Product> AddAsync(string name, decimal price)
    {
        var product = new Product { Name = name, Price = price };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, string name, decimal price)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return null;

        product.Name = name;
        product.Price = price;
        await db.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return false;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return true;
    }

}

