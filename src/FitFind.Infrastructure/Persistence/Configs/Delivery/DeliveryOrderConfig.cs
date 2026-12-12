using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Delivery;

public sealed class DeliveryOrderConfig : IEntityTypeConfiguration<TbDeliveryOrder>
{
    public void Configure(EntityTypeBuilder<TbDeliveryOrder> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_DeliveryOrders_DeliveryFee", "[DeliveryFeeAmount] >= 0");
            table.HasCheckConstraint("CK_DeliveryOrders_SubtotalAmount", "[SubtotalAmount] >= 0");
            table.HasCheckConstraint("CK_DeliveryOrders_TotalAmount", "[TotalAmount] >= 0");
        });

        builder.Property(e => e.Status).HasDefaultValue(DeliveryOrderStatus.Submitted);
        builder.Property(e => e.DeliveryFeeAmount).HasPrecision(18, 2).HasDefaultValue(0m);
        builder.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
        builder.Property(e => e.CustomerNote).HasMaxLength(1000);
        builder.Property(e => e.MerchantNote).HasMaxLength(1000);
        builder.Property(e => e.RecipientName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.TrackingReference).HasMaxLength(100);
        builder.Property(e => e.DeliveryProvider).HasMaxLength(100);

        builder.
        HasOne(e => e.Branch).
        WithMany(e => e.DeliveryOrders).
        HasForeignKey(e => e.BranchId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.DeliveryOrders).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.DeliveryOrders).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.CustomerId, "IX_DeliveryOrders_CustomerId");
        builder.HasIndex(e => e.BranchId, "IX_DeliveryOrders_BranchId");
        builder.HasIndex(e => e.AddressId, "IX_DeliveryOrders_AddressId");
    }
}
