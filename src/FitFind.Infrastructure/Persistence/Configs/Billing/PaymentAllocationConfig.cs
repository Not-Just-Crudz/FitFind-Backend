using FitFind.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class PaymentAllocationConfig : IEntityTypeConfiguration<TbPaymentAllocation>
{
    public void Configure(EntityTypeBuilder<TbPaymentAllocation> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_PaymentAllocations_Amount", "[AllocatedAmount] > 0");
        });

        builder.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        builder.Property(e => e.QrCode).HasMaxLength(500);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.PaymentAllocations).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Reservation).
        WithMany(e => e.PaymentAllocations).
        HasForeignKey(e => e.ReservationId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.DeliveryOrder).
        WithMany(e => e.PaymentAllocations).
        HasForeignKey(e => e.DeliveryOrderId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Subscription).
        WithMany(e => e.PaymentAllocations).
        HasForeignKey(e => e.SubscriptionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.PaymentTransactionId, "IX_PaymentAllocations_PaymentTransactionId");
    }
}
