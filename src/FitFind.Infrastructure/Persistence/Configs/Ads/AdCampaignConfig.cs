using FitFind.Domain.Entities.Ads;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Ads;

public sealed class AdCampaignConfig : IEntityTypeConfiguration<TbAdCampaign>
{
    public void Configure(EntityTypeBuilder<TbAdCampaign> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.Status).HasDefaultValue(AdCampaignStatus.Draft);
        builder.Property(e => e.StartAtUtc).HasPrecision(3);
        builder.Property(e => e.EndAtUtc).HasPrecision(3);
        builder.Property(e => e.BudgetAmount).HasPrecision(18, 2);
        builder.Property(e => e.FeatureUnitsUsed).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Business).
        WithMany(e => e.AdCampaigns).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.AdCampaigns).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.AdCampaigns).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PlanFeature).
        WithMany(e => e.AdCampaigns).
        HasForeignKey(e => e.PlanFeatureId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.BusinessId, "IX_AdCampaigns_BusinessId");
        builder.HasIndex(e => e.Status, "IX_AdCampaigns_Status");
    }
}
