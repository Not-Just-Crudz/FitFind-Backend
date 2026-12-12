using FitFind.Domain.Entities.Billing.Refund;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class RefundItemConfig : IEntityTypeConfiguration<TbRefundItem>
{
    public void Configure(EntityTypeBuilder<TbRefundItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_RefundItems_Amount", "[Amount] > 0");
        });

        builder.Property(e => e.Amount).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Refund).
        WithMany(e => e.Items).
        HasForeignKey(e => e.RefundId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.RefundId, "IX_RefundItems_RefundId");
    }
}
