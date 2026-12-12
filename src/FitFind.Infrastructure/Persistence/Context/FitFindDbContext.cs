using FitFind.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Infra.Context;
using System.Reflection;
using Utils.Format;

namespace FitFind.Infrastructure.Persistence.Context;

public partial class FitFindDbContext : SharedKernelDbContext<TbUser, TbRole>
{
    public FitFindDbContext(DbContextOptions<FitFindDbContext> options) : base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>().HaveMaxLength(100);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);

        #region Identity Tables Schema

        builder.Entity<TbUser>()
            .ToTable("Users", SchemaResolver.Identity);

        builder.Entity<TbRole>()
            .ToTable("Roles", SchemaResolver.Identity);

        builder.Entity<IdentityUserRole<Guid>>()
            .ToTable("UserRoles", SchemaResolver.Identity);

        builder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("UserClaims", SchemaResolver.Identity);

        builder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("UserLogins", SchemaResolver.Identity);

        builder.Entity<IdentityUserToken<Guid>>()
            .ToTable("UserTokens", SchemaResolver.Identity);

        builder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("RoleClaims", SchemaResolver.Identity);

        builder.Entity<IdentityPasskeyData>(b =>
        {
            b.HasNoKey();
            b.ToTable("PasskeyData", SchemaResolver.Identity);
        });

        #endregion

        foreach (IMutableEntityType entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(SharedKernelBaseTable).IsAssignableFrom(entityType.ClrType))
            {
                EntityTypeBuilder? entity = builder.Entity(entityType.ClrType);

                // Table names and schemas are centralized here and in SchemaResolver.
                entity.ToTable(
                    FormatHelper.RemovePrefix($"{FormatHelper.Pluralize(entityType.ClrType.Name)}", "Tb"),
                    SchemaResolver.Resolve(entityType.ClrType));
            }
        }

        OnModelCreatingPartial(builder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
