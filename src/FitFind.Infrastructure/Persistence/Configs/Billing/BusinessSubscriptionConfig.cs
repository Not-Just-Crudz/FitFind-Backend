using FitFind.Domain.Entities.Subscription;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Billing;

public sealed class BusinessSubscriptionConfig : IEntityTypeConfiguration<TbBusinessSubscription>
{
    public void Configure(EntityTypeBuilder<TbBusinessSubscription> builder)
    {
        builder.Property(e => e.Status).HasDefaultValue(BusinessSubscriptionStatus.PendingPayment);

        builder.
        HasOne(e => e.Business).
        WithMany(e => e.BusinessSubscriptions).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Plan).
        WithMany(e => e.BusinessSubscriptions).
        HasForeignKey(e => e.PlanId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.PaymentTransaction).
        WithMany(e => e.BusinessSubscriptions).
        HasForeignKey(e => e.PaymentTransactionId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.BusinessId, "IX_BusinessSubscriptions_BusinessId");
        builder.HasIndex(e => e.PlanId, "IX_BusinessSubscriptions_PlanId");
    }
}
