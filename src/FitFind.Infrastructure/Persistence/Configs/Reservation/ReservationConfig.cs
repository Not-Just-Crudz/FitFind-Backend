using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Reservation;

public sealed class ReservationConfig : IEntityTypeConfiguration<TbReservation>
{
    public void Configure(EntityTypeBuilder<TbReservation> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Reservations_Fee", "[ReservationFeeAmount] >= 0");
        });
        builder.Property(e => e.Status).HasDefaultValue(ReservationStatus.Pending);
        builder.Property(e => e.ReservationFeeAmount).HasPrecision(18, 2).HasDefaultValue(0m);
        builder.Property(e => e.CustomerNote).HasMaxLength(1000);
        builder.Property(e => e.MerchantNote).HasMaxLength(1000);

        builder.
        HasOne(e => e.Branch).
        WithMany(e => e.Reservations).
        HasForeignKey(e => e.BranchId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.Reservations).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.Reservations).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.CustomerId, "IX_Reservations_CustomerId");
        builder.HasIndex(e => new
        {
            e.BranchId,
            e.Status
        }, "IX_Reservations_Branch_Status");
    }
}
