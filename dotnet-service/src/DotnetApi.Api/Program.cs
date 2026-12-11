using DotnetApi.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<IItemStore, InMemoryItemStore>();

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapGet("/api/items", (IItemStore store) => store.GetAll());
app.MapPost("/api/items", (CreateItemRequest req, IItemStore store) =>
{
    if (string.IsNullOrWhiteSpace(req.Name))
        return Results.BadRequest(new { error = "Name is required." });

    var item = store.Add(req.Name);
    return Results.Created($"/api/items/{item.Id}", item);
});

app.Run();

// Exposes Program to WebApplicationFactory in integration tests.
public partial class Program { }
