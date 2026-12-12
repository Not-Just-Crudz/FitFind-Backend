using FitFind.Domain.Entities.Reservation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Reservation;

public sealed class ReservationItemConfig : IEntityTypeConfiguration<TbReservationItem>
{
    public void Configure(EntityTypeBuilder<TbReservationItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_ReservationItems_Quantity", "[Quantity] > 0");
            table.HasCheckConstraint("CK_ReservationItems_UnitPrice", "[UnitPriceSnapshot] >= 0");
        });

        builder.Property(e => e.ProductNameSnapshot).HasMaxLength(240).IsRequired();
        builder.Property(e => e.VariantSnapshot).HasMaxLength(500);
        builder.Property(e => e.SKUSnapshot).HasMaxLength(100);
        builder.Property(e => e.Quantity).HasPrecision(18, 2);
        builder.Property(e => e.UnitPriceSnapshot).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Reservation).
        WithMany(e => e.ReservationItems).
        HasForeignKey(e => e.ReservationId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.ProductVariant).
        WithMany(e => e.ReservationItems).
        HasForeignKey(e => e.ProductVariantId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.ReservationId, "IX_ReservationItems_ReservationId");
        builder.HasIndex(e => e.ProductVariantId, "IX_ReservationItems_ProductVariantId");
    }
}
