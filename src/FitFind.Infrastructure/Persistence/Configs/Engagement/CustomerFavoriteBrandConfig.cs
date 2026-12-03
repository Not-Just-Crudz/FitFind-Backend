using FitFind.Domain.Entities.Engagement;
using FitFind.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Engagement;

public sealed class CustomerFavoriteBrandConfig : IEntityTypeConfiguration<TbCustomerFavoriteBrand>
{
    public void Configure(EntityTypeBuilder<TbCustomerFavoriteBrand> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(e => e.BrandName)
            .HasMaxLength(160);

        builder.HasOne<TbUser>()
            .WithMany()
            .HasForeignKey(e => e.CustomerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(
            e => new { e.CustomerUserId, e.BrandName },
            "UQ_CustomerFavoriteBrands_Customer_Brand")
            .IsUnique();
    }
}
