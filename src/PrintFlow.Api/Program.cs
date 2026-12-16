using System.Globalization;
using System.Reflection;
using PrintFlow.Api.Endpoints;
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
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddInfrastructure(builder.Configuration);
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
        //`dotnet PrintFlow.Api.dll --migrate` applies migrations and exits (used by the production migrator container).
        await app.Services.MigrateDatabaseAsync();
        return 0;
    }
    if(app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
    {
        await app.Services.MigrateDatabaseAsync();
    }
    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseSerilogRequestLogging();
    app.UseCors();

    if(app.Configuration.GetValue<bool>("OpenApi:Enabled"))
    {
        app.MapApiDocumentation();
    }
    app.MapHealthEndpoints();
    app.MapSystemEndpoints();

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