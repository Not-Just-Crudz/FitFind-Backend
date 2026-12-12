using FitFind.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Accounting;

public sealed class AccountConfig : IEntityTypeConfiguration<TbAccount>
{
    public void Configure(EntityTypeBuilder<TbAccount> builder)
    {
        builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(500);

        builder.HasOne(e => e.ParentAccount).
        WithMany(e => e.ChildAccounts).
        HasForeignKey(e => e.ParentAccountId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Business).
        WithMany(e => e.Accounts).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.Code, "UX_Accounts_Code").IsUnique();
        builder.HasIndex(e => e.BusinessId, "IX_Accounts_BusinessId");
    }
}
