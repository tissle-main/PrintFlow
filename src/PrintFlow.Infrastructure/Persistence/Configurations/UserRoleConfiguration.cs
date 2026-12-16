using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrintFlow.Infrastructure.Persistence.Configurations;

internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<Guid>>
{
    #region IEntityTypeConfiguration<IdentityUserRole<Guid>>
    public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
    {
        builder.ToTable("user_roles");

        //PrintFlow gives every user exactly one role.
        builder.HasIndex(static ur => ur.UserId).IsUnique();
    }
    #endregion
}