using FitFind.Domain.Entities.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Delivery;

public sealed class DeliveryOrderItemConfig : IEntityTypeConfiguration<TbDeliveryOrderItem>
{
    public void Configure(EntityTypeBuilder<TbDeliveryOrderItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_DeliveryOrderItems_Quantity", "[Quantity] > 0");
            table.HasCheckConstraint("CK_DeliveryOrderItems_UnitPrice", "[UnitPriceSnapshot] >= 0");
        });

        builder.Property(e => e.ProductNameSnapshot).HasMaxLength(240).IsRequired();
        builder.Property(e => e.VariantSnapshot).HasMaxLength(500);
        builder.Property(e => e.SKUSnapshot).HasMaxLength(100);
        builder.Property(e => e.UnitPriceSnapshot).HasPrecision(18, 2);

        builder.
        HasOne(e => e.DeliveryOrder).
        WithMany(e => e.DeliveryOrderItems).
        HasForeignKey(e => e.DeliveryOrderId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.ProductVariant).
        WithMany(e => e.DeliveryOrderItems).
        HasForeignKey(e => e.ProductVariantId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.DeliveryOrderId, "IX_DeliveryOrderItems_DeliveryOrderId");
        builder.HasIndex(e => e.ProductVariantId, "IX_DeliveryOrderItems_ProductVariantId");
    }
}
