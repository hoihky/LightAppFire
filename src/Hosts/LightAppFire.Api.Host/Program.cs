using LightAppFire.Hosting;
using LightAppFire.Modules.Catalog.Infrastructure;
using LightAppFire.Modules.Catalog.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "LightAppFire API",
            Description =
                "LightAppFire modular monolith API with versioned routes, RFC 7807 errors, and CQRS endpoints.",
            Version = "v1",
        };

        return Task.CompletedTask;
    });
});

builder.Services.AddLightAppFire(builder.Configuration, lightAppFire =>
{
    lightAppFire.AddModule<CatalogModule>();
});

var app = builder.Build();

app.UseLightAppFire();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

await CatalogModule.MigrateCatalogDatabaseAsync(app.Services);

app.MapLightAppFireHealthChecks();
app.MapLightAppFireDiagnostics();
app.MapLightAppFireModules();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();

/// <summary>Entry point type for integration tests.</summary>
public partial class Program;
