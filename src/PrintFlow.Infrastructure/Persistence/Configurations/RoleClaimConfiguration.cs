using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PrintFlow.Infrastructure.Persistence.Configurations;

internal sealed class RoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<Guid>>
{
    #region IEntityTypeConfiguration<IdentityRoleClaim<Guid>>
    public void Configure(EntityTypeBuilder<IdentityRoleClaim<Guid>> builder)
    {
        builder.ToTable("role_claims");

        //The naming convention would derive the name from the default Identity table, before "roles" is applied.
        ReferenceCollectionBuilder<IdentityRole<Guid>, IdentityRoleClaim<Guid>> role = builder.HasOne<IdentityRole<Guid>>().WithMany().HasForeignKey(
            foreignKeyExpression: static rc => rc.RoleId
        );
        role.HasConstraintName("fk_role_claims_roles_role_id");
    }
    #endregion
}