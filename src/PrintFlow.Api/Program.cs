using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;
using PrintFlow.Api.Endpoints;
using PrintFlow.Api.Errors;
using PrintFlow.Api.Extensions;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Diagnostics;
using PrintFlow.Infrastructure;
using Serilog;

LoggerConfiguration bootstrapConfiguration = new();
bootstrapConfiguration.WriteTo.Console(formatProvider: CultureInfo.InvariantCulture);
Log.Logger = bootstrapConfiguration.CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
    builder.Services.AddSerilog(
        configureLogger: void(IServiceProvider services, LoggerConfiguration logger) =>
        {
            logger.ReadFrom.Configuration(builder.Configuration);
            logger.ReadFrom.Services(services);
            logger.Enrich.FromLogContext();
        }
    );
    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddMediator(static options =>
    {
        options.ServiceLifetime = ServiceLifetime.Scoped;
        options.Assemblies = [typeof(GetSystemInfoQuery)];
    });
    builder.Services.ConfigureHttpJsonOptions(static options =>
    {
        options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
    builder.Services.AddApiDocumentation();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<ApplicationExceptionHandler>();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddJwtAuthentication();
    builder.Services.AddDevelopmentCors(builder.Configuration);

    Assembly apiAssembly = Assembly.GetExecutingAssembly();
    AssemblyInformationalVersionAttribute? versionAttribute = apiAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
    ApplicationInfo applicationInfo = new(
        Name: "PrintFlow",
        Version: versionAttribute?.InformationalVersion ?? "unknown",
        Environment: builder.Environment.EnvironmentName
    );
    builder.Services.AddSingleton(applicationInfo);

    WebApplication app = builder.Build();
    if(args.Contains("--migrate"))
    {
        //`dotnet PrintFlow.Api.dll --migrate` applies migrations, seeds the administrator and exits (used by the production migrator container).
        await app.Services.MigrateDatabaseAsync();
        await app.Services.SeedAdministratorAsync();
        return 0;
    }
    if(app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        await app.Services.MigrateDatabaseAsync();
        await app.Services.SeedAdministratorAsync();
    }
    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    if(app.Configuration.GetValue<bool>("OpenApi:Enabled"))
    {
        app.MapApiDocumentation();
    }
    app.MapHealthEndpoints();
    app.MapSystemEndpoints();
    app.MapAuthEndpoints();
    app.MapAdminUserEndpoints();

    await app.RunAsync();
    return 0;
}
catch(Exception ex) when(ex is not HostAbortedException)
{
    Log.Fatal(ex, "PrintFlow API terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}