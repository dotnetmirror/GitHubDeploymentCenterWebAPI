var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var items = new List<ApiItem>
{
    new(1, "Deployment Center", "Ready"),
    new(2, "GitHub Integration", "Active")
};

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    environment = app.Environment.EnvironmentName,
    utcTime = DateTime.UtcNow
}));

app.MapGet("/api/items", () => Results.Ok(items));

app.MapPost("/api/items", (CreateItemRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new { error = "Item name is required." });
    }

    var nextId = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
    var created = new ApiItem(nextId, request.Name.Trim(), "Created");
    items.Add(created);

    return Results.Created($"/api/items/{created.Id}", created);
});

app.MapDelete("/api/items/{id:int}", (int id) =>
{
    var removed = items.RemoveAll(x => x.Id == id);
    return removed == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();

internal record ApiItem(int Id, string Name, string Status);
internal record CreateItemRequest(string Name);
