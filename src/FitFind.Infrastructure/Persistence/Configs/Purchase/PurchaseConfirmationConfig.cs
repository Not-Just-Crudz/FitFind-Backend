using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Purchase;

public sealed class PurchaseConfirmationConfig : IEntityTypeConfiguration<TbSaleConfirmation>
{
    public void Configure(EntityTypeBuilder<TbSaleConfirmation> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_PurchaseConfirmations_ExactlyOneSource",
                "(CASE WHEN [ReservationId] IS NULL THEN 0 ELSE 1 END) + (CASE WHEN [DeliveryOrderId] IS NULL THEN 0 ELSE 1 END) = 1");
        });

        builder.Property(e => e.ConfirmationStatus).HasDefaultValue(PurchaseConfirmationStatus.Confirmed);

        builder.
        HasOne(e => e.Branch).
        WithMany(e => e.PurchaseConfirmations).
        HasForeignKey(e => e.BranchId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Customer).
        WithMany().
        HasForeignKey(e => e.CustomerId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Reservation).
        WithMany(e => e.PurchaseConfirmations).
        HasForeignKey(e => e.ReservationId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.DeliveryOrder).
        WithMany(e => e.PurchaseConfirmations).
        HasForeignKey(e => e.DeliveryOrderId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.ReservationId, "UX_PurchaseConfirmations_Reservation").
        IsUnique().
        HasFilter("[ReservationId] IS NOT NULL");

        builder.HasIndex(e => e.DeliveryOrderId, "UX_PurchaseConfirmations_DeliveryOrder").
        IsUnique().
        HasFilter("[DeliveryOrderId] IS NOT NULL");

        builder.HasIndex(e => e.CustomerId, "IX_PurchaseConfirmations_CustomerId");
        builder.HasIndex(e => e.BranchId, "IX_PurchaseConfirmations_BranchId");
    }
}
