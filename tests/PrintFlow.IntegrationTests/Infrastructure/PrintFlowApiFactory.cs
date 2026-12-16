using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace PrintFlow.IntegrationTests.Infrastructure;

public sealed class PrintFlowApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    #region Static
    public const string AdminEmail = "admin@printflow.test";
    public const string AdminPassword = "Admin_test_123";
    #endregion

    #region Instance
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:18").Build();
    #endregion

    #region Base
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:PrintFlow", this.database.GetConnectionString());
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jwt:SigningKey", "integration-tests-signing-key-0123456789abcdef");
        builder.UseSetting("Seed:AdminEmail", AdminEmail);
        builder.UseSetting("Seed:AdminPassword", AdminPassword);
    }
    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await this.database.DisposeAsync();
    }
    #endregion

    #region IAsyncLifetime
    public async ValueTask InitializeAsync()
    {
        await this.database.StartAsync();
    }
    #endregion
}