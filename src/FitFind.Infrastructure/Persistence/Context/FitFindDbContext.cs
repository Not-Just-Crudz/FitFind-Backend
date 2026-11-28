using FitFind.Domain.Entities.Auth;
using LockIn.Infra.Context;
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
            .ToTable("users");

        builder.Entity<TbRole>()
            .ToTable("roles");

        builder.Entity<IdentityUserRole<Guid>>()
            .ToTable("user_roles");

        builder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("user_claims");

        builder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("user_logins");

        builder.Entity<IdentityUserToken<Guid>>()
            .ToTable("user_tokens");

        builder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("role_claims");

        #endregion

        foreach (IMutableEntityType entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(SharedKernelBaseTable).IsAssignableFrom(entityType.ClrType))
            {
                EntityTypeBuilder? entity = builder.Entity(entityType.ClrType);

                entity.ToTable(
                    FormatHelper.RemovePrefix($"{FormatHelper.Pluralize(entityType.ClrType.Name)}", "Tb"),
                    SchemaResolver.Resolve(entityType.ClrType));
            }
        }

        OnModelCreatingPartial(builder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
