using System.Net;
using api.BgWorkers;
using api.Data;
using api.Data.Seeds;
using api.Infrastructure.Authentication;
using api.Infrastructure.ErrorHandling;
using api.Infrastructure.Logging;
using api.Infrastructure.OpenApi;
using api.Managers.RecipeSync;
using api.Managers.RecipeSync.Interfaces;
using api.Repositories.ApiKeys;
using api.Repositories.ApiKeys.Interfaces;
using api.Repositories.Categories;
using api.Repositories.Categories.Interfaces;
using api.Repositories.Logs;
using api.Repositories.Logs.Interfaces;
using api.Repositories.Recipes;
using api.Repositories.Recipes.Interfaces;
using api.Repositories.RecipeSyncRuns;
using api.Repositories.RecipeSyncRuns.Interfaces;
using api.Services.Mambeno;
using api.Services.Mambeno.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Navn og miljø-badge til OpenAPI og Swagger UI (swagger.md)
var apiName = builder.Configuration["Api:Name"] ?? "api";
var environmentName = builder.Environment.EnvironmentName;
var environmentBadgeColor = environmentName switch
{
    "Production" => "brightgreen",
    "Development" => "orange",
    _ => "yellow"
};
var environmentBadgeMarkdown =
    $"![{environmentName}](https://img.shields.io/badge/env-{Uri.EscapeDataString(environmentName)}-{environmentBadgeColor})";

// Serilog og log-database (logging.md)
var logDatabaseSettings = new LogDatabaseSettings(builder.Environment.ContentRootPath);
Directory.CreateDirectory(Path.GetDirectoryName(logDatabaseSettings.DatabasePath)!);
builder.Services.AddSingleton(logDatabaseSettings);
builder.Host.UseSerilog((_, _, loggerConfiguration) => loggerConfiguration
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.SQLite(
        sqliteDbPath: logDatabaseSettings.DatabasePath,
        tableName: LogDatabaseSettings.TableName,
        storeTimestampInUtc: true,
        maxDatabaseSize: LogDatabaseSettings.SinkMaxSizeMegabytes,
        rollOver: false));

builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// OpenAPI (swagger.md)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<ApiKeySecuritySchemeTransformer>();
    options.AddOperationTransformer<AccessDescriptionTransformer>();
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = apiName;
        document.Info.Description = environmentBadgeMarkdown;
        document.Servers?.Clear();
        return Task.CompletedTask;
    });
});

builder.Services.AddHttpClient();

// app.db (dbcontext.md). Data Source er relativ i appsettings og gøres absolut ud fra ContentRootPath.
var appDb = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("Default") ?? "Data Source=app_dbs/app.db");
appDb.DataSource = Path.Combine(builder.Environment.ContentRootPath, appDb.DataSource);
Directory.CreateDirectory(Path.GetDirectoryName(appDb.DataSource)!);
builder.Services.AddDbContext<ApiDbContext>(options => options.UseSqlite(appDb.ToString()));

// Authentication (authentication.md)
builder.Services.AddAuthentication(ApiKeyAuthenticationOptions.Scheme)
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationOptions.Scheme, null);

builder.Services.AddAuthorization(options =>
{
    // Alt kræver en nøgle, medmindre det har [AllowAnonymous].
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy(AuthorizationPolicies.MasterKeyOnly, policy =>
        policy.RequireClaim(ApiKeyClaimTypes.KeyType, ApiKeyClaimTypes.Master));
});

// Repositories
builder.Services.AddScoped<ILogRepository, LogRepository>();
builder.Services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IRecipeSyncRunRepository, RecipeSyncRunRepository>();

// Managers
builder.Services.AddScoped<IRecipeSyncManager, RecipeSyncManager>();

// Eksterne services
builder.Services.AddHttpClient("Mambeno")
    .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.All });
builder.Services.AddScoped<IMambenoConfigurationProvider, MambenoConfigurationProvider>();
builder.Services.AddScoped<MambenoHttpClientFactory>();
builder.Services.AddScoped<IMambenoService, MambenoService>();

// Workers
builder.Services.AddHostedService<LogCleanupWorker>();
builder.Services.AddHostedService<RecipeSyncWorker>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    await dbContext.Database.MigrateAsync();
    await DataSeeder.SeedAsync(dbContext);
}

// Exceptions og tomme 4xx/5xx-svar bliver til ProblemDetails (errorhandling.md)
app.UseExceptionHandler();
app.UseStatusCodePages();

// GET / -> Swagger UI. Middleware, ikke et endpoint (swagger.md).
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && HttpMethods.IsGet(context.Request.Method))
    {
        context.Response.Redirect("/swagger");
        return;
    }

    await next();
});
app.MapOpenApi().AllowAnonymous();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", apiName);
    options.DocumentTitle = apiName;
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    options.DefaultModelsExpandDepth(-1);
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
