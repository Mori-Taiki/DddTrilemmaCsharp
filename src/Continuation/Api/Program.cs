using System.Text.Json.Serialization;
using Demo.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter())
);
builder.Services.AddProblemDetails();

var dbPath = Path.GetFullPath(
    builder.Configuration["DatabasePath"]
        ?? Path.Combine(builder.Environment.ContentRootPath, "app.db")
);
builder.Services.AddDbContextFactory<AppDb>(o =>
    o.UseSqlite(
        new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = dbPath }.ToString()
    )
);
builder.Services.AddScoped<IViewFactReader, EfCoreViewFactReader>();
builder.Services.AddScoped<ViewDecisionService>();

var app = builder.Build();
app.UseExceptionHandler();

await using (var scope = app.Services.CreateAsyncScope())
{
    await SeedData.EnsureSeededAsync(scope.ServiceProvider.GetRequiredService<AppDb>());
}

app.MapGet("/", () =>
    new
    {
        app = "DDD Decision demo",
        endpoints = new[]
        {
            "GET /stories",
            "GET /stories/{id}/view?viewer=guest",
            "PUT /stories/{id}/visibility",
        },
    }
);

StoryEndpoints.Map(app);

app.Run();

public partial class Program { }
