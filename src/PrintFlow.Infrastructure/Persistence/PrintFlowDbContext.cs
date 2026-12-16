using Microsoft.EntityFrameworkCore;

namespace PrintFlow.Infrastructure.Persistence;

internal sealed class PrintFlowDbContext(DbContextOptions<PrintFlowDbContext> options) : DbContext(options)
{
    #region Base
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PrintFlowDbContext).Assembly);
    }
    #endregion
}