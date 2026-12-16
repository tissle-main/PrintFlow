using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Errors;
using PrintFlow.Domain.Users;
using PrintFlow.Infrastructure.Identity;
using PrintFlow.Infrastructure.Persistence;

namespace PrintFlow.Infrastructure;

public static partial class DependencyInjection
{
    private const string ConnectionStringName = "PrintFlow";

    [LoggerMessage(Level = LogLevel.Information, Message = "Applying {Count} pending migration(s)")]
    private static partial void LogApplyingMigrations(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Administrator seeding skipped: Seed:AdminEmail or Seed:AdminPassword is not configured")]
    private static partial void LogAdministratorSeedSkipped(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Administrator seeding skipped: the user already exists")]
    private static partial void LogAdministratorExists(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Administrator account created")]
    private static partial void LogAdministratorCreated(ILogger logger);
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

        IdentityBuilder identity = services.AddIdentityCore<ApplicationUser>(static options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 8;
        });
        identity.AddRoles<IdentityRole<Guid>>();
        identity.AddEntityFrameworkStores<PrintFlowDbContext>();
        services.AddScoped<IIdentityService, IdentityService>();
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
    public static async Task SeedAdministratorAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        ILogger logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DependencyInjection));

        string? email = configuration["Seed:AdminEmail"];
        string? password = configuration["Seed:AdminPassword"];
        if(!IsConfigured(email, password))
        {
            LogAdministratorSeedSkipped(logger);
            return;
        }

        UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if(await userManager.FindByEmailAsync(email) is not null)
        {
            LogAdministratorExists(logger);
            return;
        }

        IIdentityService identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();
        try
        {
            await identityService.CreateUserAsync(email.Trim(), password, UserRole.Admin, cancellationToken);
        }
        catch(RequestValidationException ex)
        {
            string details = string.Join(" ", ex.Errors.Values.SelectMany(static messages => messages));
            throw new InvalidOperationException($"The seed administrator is invalid: {details}", ex);
        }
        LogAdministratorCreated(logger);

        static bool IsConfigured([NotNullWhen(true)] string? email, [NotNullWhen(true)] string? password)
        {
            return !string.IsNullOrWhiteSpace(email) && !string.IsNullOrEmpty(password);
        }
    }
}