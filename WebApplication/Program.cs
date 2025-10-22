using WebApplication;
using WebApp = Microsoft.AspNetCore.Builder.WebApplication;

var builder = WebApp.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.Configure<HostOptions>(options =>
{
    options.ServicesStartConcurrently = false;
});

builder.Services.AddDatabaseService(configure => 
{
    configure.UseConnectionString("Test");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/base", () => "Всем привет!");

app.MapGet("/context", async (context) =>
{
    var request = context.Request;

    await Task.FromResult("Всем привет!");
});

app.MapGet("/db", (DatabaseService db) => { db.Connect(); });

app.Run();

public static class DatabaseServiceExtensions
{
    
public static IServiceCollection AddDatabaseService(
    this IServiceCollection services,
    Action<DatabaseOptionsBuilder> configureBuilder)
{
    services.AddSingleton<DatabaseServiceOptions>(_ =>
    {
        var builder = new DatabaseOptionsBuilder();

        configureBuilder(builder);

        return builder.Options;
    });

    services.AddScoped<DatabaseService>();

    return services;
}
}
