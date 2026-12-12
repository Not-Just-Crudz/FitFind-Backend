using FitFind.Domain.Entities.Subscription.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class FeatureValueConfig : IEntityTypeConfiguration<TbFeatureValue>
{
    public void Configure(EntityTypeBuilder<TbFeatureValue> builder)
    {
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Desc).HasMaxLength(500);
    }
}
