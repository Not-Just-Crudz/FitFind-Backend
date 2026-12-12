using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Subscription.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class SubscriptionPlanConfig : IEntityTypeConfiguration<TbSubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<TbSubscriptionPlan> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_SubscriptionPlans_Price", "[Price] >= 0");
            table.HasCheckConstraint("CK_SubscriptionPlans_BillingPeriodValue", "[BillingPeriodValue] > 0");
        });

        builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.Price).HasPrecision(18, 2);

        builder.
        HasOne(e => e.Currency).
        WithMany(e => e.SubscriptionPlans).
        HasForeignKey(e => e.CurrencyId).
        OnDelete(DeleteBehavior.Restrict);
    }
}
