using FitFind.Domain.Entities.Delivery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Delivery;

public sealed class DeliveryReturnItemConfig : IEntityTypeConfiguration<TbDeliveryReturnItem>
{
    public void Configure(EntityTypeBuilder<TbDeliveryReturnItem> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_DeliveryReturnItems_Quantity", "[QuantityReturned] > 0");
        });

        builder.
        HasOne(e => e.DeliveryReturn).
        WithMany(e => e.Items).
        HasForeignKey(e => e.DeliveryReturnId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.DeliveryOrderItem).
        WithMany(e => e.DeliveryReturnItems).
        HasForeignKey(e => e.DeliveryOrderItemId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.DeliveryReturnId, "IX_DeliveryReturnItems_DeliveryReturnId");
    }
}
