using FitFind.Domain.Entities.Billing.Refund;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class RefundConfig : IEntityTypeConfiguration<TbRefund>
{
    public void Configure(EntityTypeBuilder<TbRefund> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Refunds_Amount", "[Amount] >= 0");
        });

        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.Status).HasDefaultValue(RefundStatus.Pending);
        builder.Property(e => e.Provider).HasDefaultValue(PaymentProviderType.Unknown);
        builder.Property(e => e.ProviderReference).HasMaxLength(200);
        builder.Property(e => e.Reason).HasMaxLength(1000);
        builder.Property(e => e.FailureReason).HasMaxLength(500);

        builder.
        HasOne(e => e.Customer).
        WithMany(e => e.Refunds).
        HasForeignKey(e => e.CustomerId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.Refunds).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.Refunds).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.DeliveryReturn).
        WithMany(e => e.Refunds).
        HasForeignKey(e => e.DeliveryReturnId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.PaymentTransactionId, "IX_Refunds_PaymentTransactionId");
        builder.HasIndex(e => e.Status, "IX_Refunds_Status");
    }
}
