using FitFind.Domain.Entities.Ads;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Ads;

public sealed class AdTargetingTagConfig : IEntityTypeConfiguration<TbAdTargetingTag>
{
    public void Configure(EntityTypeBuilder<TbAdTargetingTag> builder)
    {
        builder.
        HasOne(e => e.AdTargeting).
        WithMany(e => e.Tags).
        HasForeignKey(e => e.AdTargetingId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.ProductTag).
        WithMany(e => e.AdTargetings).
        HasForeignKey(e => e.ProductTagId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.AdTargetingId, "IX_AdTargetingTags_AdTargetingId");
    }
}
