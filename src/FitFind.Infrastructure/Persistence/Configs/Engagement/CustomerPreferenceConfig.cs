using FitFind.Domain.Entities.Engagement;
using FitFind.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Engagement;

public sealed class CustomerPreferenceConfig : IEntityTypeConfiguration<TbCustomerPreference>
{
    public void Configure(EntityTypeBuilder<TbCustomerPreference> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_CustomerPreferences_Audience",
                "[Audience] IS NULL OR [Audience] IN (N'Men',N'Women',N'Kids',N'Unisex')");
            table.HasCheckConstraint(
                "CK_CustomerPreferences_Budget",
                "[BudgetMinAmount] IS NULL OR [BudgetMaxAmount] IS NULL OR " +
                "[BudgetMinAmount] <= [BudgetMaxAmount]");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(e => e.Audience)
            .HasConversion<string>()
            .HasMaxLength(30);
        builder.Property(e => e.PreferredStyle)
            .HasMaxLength(100);
        builder.Property(e => e.PreferredColor)
            .HasMaxLength(100);
        builder.Property(e => e.BudgetMinAmount)
            .HasPrecision(18, 2);
        builder.Property(e => e.BudgetMaxAmount)
            .HasPrecision(18, 2);

        builder.HasOne<TbUser>()
            .WithMany()
            .HasForeignKey(e => e.CustomerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.CustomerUserId, "UQ_CustomerPreferences_Customer")
            .IsUnique();
    }
}
