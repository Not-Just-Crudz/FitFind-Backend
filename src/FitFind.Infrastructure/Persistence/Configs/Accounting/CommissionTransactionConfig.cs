using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Accounting;

public sealed class CommissionTransactionConfig : IEntityTypeConfiguration<TbCommissionTransaction>
{
    public void Configure(EntityTypeBuilder<TbCommissionTransaction> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_CommissionTransactions_Amount", "[Amount] >= 0");
            table.HasCheckConstraint("CK_CommissionTransactions_Rate", "[CommissionRatePercentage] >= 0");
        });

        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.CommissionRatePercentage).HasPrecision(9, 4);
        builder.Property(e => e.Status).HasDefaultValue(CommissionTransactionStatus.Pending);
        builder.Property(e => e.SettledAtUtc).HasPrecision(3);

        builder.HasOne(e => e.Seller).
        WithMany(e => e.CommissionTransactions).
        HasForeignKey(e => e.SellerId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Business).
        WithMany(e => e.CommissionTransactions).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.DeliveryOrder).
        WithMany(e => e.CommissionTransactions).
        HasForeignKey(e => e.DeliveryOrderId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.PaymentTransaction).
        WithMany(e => e.CommissionTransactions).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Currency).
        WithMany(e => e.CommissionTransactions).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.SellerId, "IX_CommissionTransactions_SellerId");
        builder.HasIndex(e => e.BusinessId, "IX_CommissionTransactions_BusinessId");
    }
}
