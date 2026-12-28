var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// ဒါက dependency injection ပဲ။ Endpoint တွေက ProductService ကို ကိုယ်တိုင် မဆောက်ဘူး၊ 
// framework က ဆောက်ပြီး ပေးတာကို လက်ခံသုံးတာ။
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/products", (ProductService service) =>
    Results.Ok(service.GetAll()));

app.MapGet("/products/{id:int}", (int id, ProductService service) =>
{
    var product = service.GetById(id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", (CreateProductRequest request, ProductService service) =>
{
    var created = service.Add(request.Name, request.Price);
    return Results.Created($"/products/{created.Id}", created);
});

app.Run();

record Product(int Id, string Name, decimal Price);
record CreateProductRequest(string Name, decimal Price);

class ProductService
{
    private readonly List<Product> _products =
    [
        new Product(1, "Coffee", 5000),
        new Product(2, "Notebook", 15000),
        new Product(3, "Headphones", 45000)
    ];

    public List<Product> GetAll() => _products;

    public Product? GetById(int id) =>
        _products.FirstOrDefault(p => p.Id == id);

    public Product Add(string name, decimal price)
    {
        var product = new Product(_products.Max(p => p.Id) + 1, name, price);
        _products.Add(product);
        return product;
    }
}