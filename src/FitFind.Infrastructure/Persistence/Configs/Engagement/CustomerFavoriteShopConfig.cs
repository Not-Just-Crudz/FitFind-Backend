using FitFind.Domain.Entities.Engagement;
using FitFind.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Engagement;

public sealed class CustomerFavoriteShopConfig : IEntityTypeConfiguration<TbCustomerFavoriteShop>
{
    public void Configure(EntityTypeBuilder<TbCustomerFavoriteShop> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.HasOne<TbUser>()
            .WithMany()
            .HasForeignKey(e => e.CustomerUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Business)
            .WithMany()
            .HasForeignKey(e => e.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(
            e => new { e.CustomerUserId, e.BusinessId },
            "UQ_CustomerFavoriteShops_Customer_Business")
            .IsUnique();
    }
}
