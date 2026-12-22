var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

var app = builder.Build();
app.MapDefaultEndpoints();

var greeting = app.Configuration["Greeting"] ?? "no Greeting setting found";

app.MapGet("/", () => greeting);
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/expenses", () => Results.Ok(new[]
{
    new { id = 1, merchant = "Sample Cafe", amount = 250.00m, category = "Food" }
}));

app.Run();
