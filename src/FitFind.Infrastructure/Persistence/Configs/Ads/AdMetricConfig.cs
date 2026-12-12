using FitFind.Domain.Entities.Ads;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Ads;

public sealed class AdMetricConfig : IEntityTypeConfiguration<TbAdMetric>
{
    public void Configure(EntityTypeBuilder<TbAdMetric> builder)
    {
        builder.Property(e => e.MetricDate).HasPrecision(3);
        builder.Property(e => e.SpendAmount).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Campaign).
        WithMany(e => e.Metrics).
        HasForeignKey(e => e.CampaignId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.AdMetrics).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new
        {
            e.CampaignId,
            e.MetricDate
        }, "IX_AdMetrics_Campaign_Date");
    }
}
