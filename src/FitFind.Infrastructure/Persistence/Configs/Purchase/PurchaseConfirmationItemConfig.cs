using FitFind.Domain.Entities.Purchase;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Purchase;

public sealed class PurchaseConfirmationItemConfig : IEntityTypeConfiguration<TbSaleConfirmationItem>
{
    public void Configure(EntityTypeBuilder<TbSaleConfirmationItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_PurchaseConfirmationItems_ExactlyOneSourceItem",
                "(CASE WHEN [ReservationItemId] IS NULL THEN 0 ELSE 1 END) + (CASE WHEN [DeliveryOrderItemId] IS NULL THEN 0 ELSE 1 END) = 1");
            table.HasCheckConstraint("CK_PurchaseConfirmationItems_Quantity", "[QuantityPurchased] > 0");
            table.HasCheckConstraint("CK_PurchaseConfirmationItems_UnitPrice", "[UnitPriceSnapshot] >= 0");
        });

        builder.Property(e => e.ProductNameSnapshot).HasMaxLength(240).IsRequired();
        builder.Property(e => e.VariantSnapshot).HasMaxLength(500);
        builder.Property(e => e.UnitPriceSnapshot).HasPrecision(18, 2);

        builder.
        HasOne(e => e.PurchaseConfirmation).
        WithMany(e => e.PurchaseConfirmationItems).
        HasForeignKey(e => e.PurchaseConfirmationId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.ReservationItem).
        WithMany(e => e.PurchaseConfirmationItems).
        HasForeignKey(e => e.ReservationItemId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.DeliveryOrderItem).
        WithMany(e => e.PurchaseConfirmationItems).
        HasForeignKey(e => e.DeliveryOrderItemId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.ProductVariant).
        WithMany(e => e.PurchaseConfirmationItems).
        HasForeignKey(e => e.ProductVariantId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new
        {
            e.PurchaseConfirmationId,
            e.ProductVariantId
        }, "IX_PurchaseConfirmationItems_Purchase_Variant");
    }
}
