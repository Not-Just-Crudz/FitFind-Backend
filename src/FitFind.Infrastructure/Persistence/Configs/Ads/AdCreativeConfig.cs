using FitFind.Domain.Entities.Ads;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Ads;

public sealed class AdCreativeConfig : IEntityTypeConfiguration<TbAdCreative>
{
    public void Configure(EntityTypeBuilder<TbAdCreative> builder)
    {
        builder.Property(e => e.Headline).HasMaxLength(200);
        builder.Property(e => e.BodyText).HasMaxLength(2000);
        builder.Property(e => e.ImageUrl).HasMaxLength(1000);
        builder.Property(e => e.VideoUrl).HasMaxLength(1000);
        builder.Property(e => e.TargetUrl).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.IsActive).HasDefaultValue(true);

        builder.
        HasOne(e => e.Campaign).
        WithMany(e => e.Creatives).
        HasForeignKey(e => e.CampaignId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.CampaignId, "IX_AdCreatives_CampaignId");
    }
}
