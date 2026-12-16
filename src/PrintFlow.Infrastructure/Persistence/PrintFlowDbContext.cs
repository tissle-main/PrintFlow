using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrintFlow.Infrastructure.Identity;

namespace PrintFlow.Infrastructure.Persistence;

internal sealed class PrintFlowDbContext(DbContextOptions<PrintFlowDbContext> options) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    #region Base
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(PrintFlowDbContext).Assembly);
    }
    #endregion
}