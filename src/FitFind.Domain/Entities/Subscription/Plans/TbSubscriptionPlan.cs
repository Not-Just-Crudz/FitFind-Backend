using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Billing;

public class TbSubscriptionPlan : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = null!;

    public int BillingPeriodValue { get; set; }
    public BillingPeriodUnitType BillingPeriodUnit { get; set; }

    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
}