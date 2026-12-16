using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PrintFlow.Infrastructure.Persistence;

internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PrintFlowDbContext>
{
    #region Static
    private const string FallbackConnectionString = "Host=localhost;Port=5432;Database=printflow;Username=printflow;Password=printflow_dev";
    #endregion

    #region IDesignTimeDbContextFactory<PrintFlowDbContext>
    public PrintFlowDbContext CreateDbContext(string[] args)
    {
        string connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__PrintFlow") ?? FallbackConnectionString;
        DbContextOptionsBuilder<PrintFlowDbContext> options = new();
        DependencyInjection.ConfigureDbContext(options, connectionString);
        return new PrintFlowDbContext(options.Options);
    }
    #endregion
}