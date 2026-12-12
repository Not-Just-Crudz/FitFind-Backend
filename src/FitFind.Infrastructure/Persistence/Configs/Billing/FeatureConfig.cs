using FitFind.Domain.Entities.Subscription.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class FeatureConfig : IEntityTypeConfiguration<TbFeature>
{
    public void Configure(EntityTypeBuilder<TbFeature> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(150);
        builder.Property(e => e.Description).HasMaxLength(500);
    }
}
