using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Delivery;

public sealed class DeliveryReturnConfig : IEntityTypeConfiguration<TbDeliveryReturn>
{
    public void Configure(EntityTypeBuilder<TbDeliveryReturn> builder)
    {
        builder.Property(e => e.Status).HasDefaultValue(DeliveryReturnStatus.Requested);
        builder.Property(e => e.Reason).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.CustomerNote).HasMaxLength(1000);
        builder.Property(e => e.MerchantNote).HasMaxLength(1000);

        builder.
        HasOne(e => e.DeliveryOrder).
        WithMany(e => e.DeliveryReturns).
        HasForeignKey(e => e.DeliveryOrderId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Branch).
        WithMany(e => e.DeliveryReturns).
        HasForeignKey(e => e.BranchId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.DeliveryOrderId, "IX_DeliveryReturns_DeliveryOrderId");
        builder.HasIndex(e => e.CustomerId, "IX_DeliveryReturns_CustomerId");
        builder.HasIndex(e => e.Status, "IX_DeliveryReturns_Status");
    }
}
