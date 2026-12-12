using FitFind.Domain.Entities.Subscription.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class PlanFeatureConfig : IEntityTypeConfiguration<TbPlanFeature>
{
    public void Configure(EntityTypeBuilder<TbPlanFeature> builder)
    {
        builder.Property(e => e.LimitValue).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Plan).
        WithMany(e => e.PlanFeatures).
        HasForeignKey(e => e.PlanId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Feature).
        WithMany(e => e.PlanFeatures).
        HasForeignKey(e => e.FeatureId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.FeatureValue).
        WithMany(e => e.PlanFeatures).
        HasForeignKey(e => e.FeatureValueId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new
        {
            e.PlanId,
            e.FeatureId
        }, "UX_PlanFeatures_Plan_Feature").IsUnique();
    }
}
