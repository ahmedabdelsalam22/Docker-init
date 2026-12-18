var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// In-memory data, just enough to show the API works inside a container.
var products = new List<Product>
{
    new(1, "Laptop", 1200m),
    new(2, "Keyboard", 45m),
    new(3, "Mouse", 20m)
};

app.MapGet("/", () => new
{
    message = "Hello from .NET inside Docker!",
    environment = app.Environment.EnvironmentName,
    machine = Environment.MachineName, // shows the container id when running in Docker
    time = DateTime.UtcNow
});

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/api/products", () => products);

app.MapGet("/api/products/{id:int}", (int id) =>
    products.FirstOrDefault(p => p.Id == id) is { } product
        ? Results.Ok(product)
        : Results.NotFound());

app.MapPost("/api/products", (Product input) =>
{
    var product = input with { Id = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1 };
    products.Add(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.Run();

record Product(int Id, string Name, decimal Price);
