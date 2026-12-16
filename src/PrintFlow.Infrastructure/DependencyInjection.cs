using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PrintFlow.Application.Abstractions;
using PrintFlow.Infrastructure.Persistence;

namespace PrintFlow.Infrastructure;

public static partial class DependencyInjection
{
    private const string ConnectionStringName = "PrintFlow";

    [LoggerMessage(Level = LogLevel.Information, Message = "Applying {Count} pending migration(s)")]
    private static partial void LogApplyingMigrations(ILogger logger, int count);
    internal static void ConfigureDbContext(DbContextOptionsBuilder options, string connectionString)
    {
        options.UseNpgsql(connectionString, static npgsql =>
        {
            npgsql.MigrationsHistoryTable("__ef_migrations_history");
        });
        options.UseSnakeCaseNamingConvention();
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(ConnectionStringName);
        if(string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");
        }
        services.AddDbContext<PrintFlowDbContext>(options =>
        {
            ConfigureDbContext(options, connectionString);
        });
        services.AddScoped<IDatabaseStatusProbe, DatabaseStatusProbe>();
        services.AddHealthChecks().AddDbContextCheck<PrintFlowDbContext>("database");
        return services;
    }
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        PrintFlowDbContext dbContext = scope.ServiceProvider.GetRequiredService<PrintFlowDbContext>();
        ILogger logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DependencyInjection));

        List<string> pending = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        LogApplyingMigrations(logger, pending.Count);
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}