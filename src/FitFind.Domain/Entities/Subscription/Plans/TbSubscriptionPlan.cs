using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Core;

namespace FitFind.Domain.Entities.Subscription.Plans;

/// <summary>
/// Subscription plan offered to businesses, including price and billing period.
/// </summary>
public class TbSubscriptionPlan : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public Guid CurrencyId { get; set; }

    public int BillingPeriodValue { get; set; }
    public BillingPeriodUnitType BillingPeriodUnit { get; set; }

    #region Relations Props
    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
    public ICollection<TbBusinessSubscription> BusinessSubscriptions { get; set; } = new List<TbBusinessSubscription>();
    public TbCurrency Currency { get; set; } = null!;
    #endregion
}