var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var mockProducts = new[]
{
    new Product(1, "Widget", 9.99m),
    new Product(2, "Gadget", 19.99m),
    new Product(3, "Gizmo", 29.99m)
};

app.MapGet("/api/products", () => mockProducts)
    .WithName("GetProducts")
    .WithOpenApi();

app.MapGet("/api/products/{id:int}", (int id) =>
{
    var product = mockProducts.FirstOrDefault(p => p.Id == id);
    return product is not null ? Results.Ok(product) : Results.NotFound();
})
    .WithName("GetProductById")
    .WithOpenApi();

app.Run();

record Product(int Id, string Name, decimal Price);
