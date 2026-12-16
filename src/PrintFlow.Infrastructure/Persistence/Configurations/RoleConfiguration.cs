using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrintFlow.Domain.Users;
using PrintFlow.Infrastructure.Identity;

namespace PrintFlow.Infrastructure.Persistence.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
{
    #region Static
    private static IdentityRole<Guid> CreateRole(UserRole role)
    {
        string name = role.ToString();
        Guid id = RoleIds.For(role);
        return new IdentityRole<Guid>
        {
            Id = id,
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = id.ToString("D", CultureInfo.InvariantCulture),
        };
    }
    #endregion

    #region IEntityTypeConfiguration<IdentityRole<Guid>>
    public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
    {
        builder.ToTable("roles");
        builder.HasIndex(static r => r.NormalizedName).HasDatabaseName("ix_roles_normalized_name").IsUnique();
        builder.HasData(CreateRole(UserRole.User), CreateRole(UserRole.Operator), CreateRole(UserRole.Admin));
    }
    #endregion
}