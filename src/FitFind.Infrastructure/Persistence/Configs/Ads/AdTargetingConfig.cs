using FitFind.Domain.Entities.Ads;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Ads;

public sealed class AdTargetingConfig : IEntityTypeConfiguration<TbAdTargeting>
{
    public void Configure(EntityTypeBuilder<TbAdTargeting> builder)
    {
        builder.Property(e => e.LocationName).HasMaxLength(200);
        builder.Property(e => e.Latitude).HasPrecision(9, 6);
        builder.Property(e => e.Longitude).HasPrecision(9, 6);

        builder.
        HasOne(e => e.Campaign).
        WithMany(e => e.Targetings).
        HasForeignKey(e => e.CampaignId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.CampaignId, "IX_AdTargetings_CampaignId");
    }
}
