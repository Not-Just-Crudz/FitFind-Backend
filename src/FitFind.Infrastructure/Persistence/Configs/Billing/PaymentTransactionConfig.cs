using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class PaymentTransactionConfig : IEntityTypeConfiguration<TbPaymentTransaction>
{
    public void Configure(EntityTypeBuilder<TbPaymentTransaction> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_PaymentTransactions_Amount", "[Amount] >= 0");
        });

        builder.Property(e => e.PaymentType).HasMaxLength(50).IsRequired();
        builder.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        builder.Property(e => e.Status).HasDefaultValue(PaymentTransactionStatus.Initiated);
        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.Provider).HasDefaultValue(PaymentProviderType.Unknown);
        builder.Property(e => e.ProviderReference).HasMaxLength(200);
        builder.Property(e => e.FailureReason).HasMaxLength(500);

        builder.
        HasOne(e => e.Business).
        WithMany(e => e.PaymentTransactions).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.PaymentTransactions).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.BusinessId, "IX_PaymentTransactions_BusinessId");
        builder.HasIndex(e => e.PayerUserId, "IX_PaymentTransactions_PayerUserId");
        builder.HasIndex(e => e.Status, "IX_PaymentTransactions_Status");
    }
}
