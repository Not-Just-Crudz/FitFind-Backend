using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Subscription.Plans;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Ads;

/// <summary>
/// Advertising campaign created by a business, including its budget, schedule, status, and subscription feature usage.
/// </summary>
public class TbAdCampaign : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public AdCampaignStatus Status { get; set; } = AdCampaignStatus.Draft;

    public Guid CurrencyId { get; set; }

    public DateTime StartAtUtc { get; set; }
    public DateTime? EndAtUtc { get; set; }

    public decimal? BudgetAmount { get; set; }
    public Guid? PaymentTransactionId { get; set; }

    public decimal? FeatureUnitsUsed { get; set; }
    public Guid? PlanFeatureId { get; set; }

    public TbBusiness? Business { get; set; }
    public TbCurrency Currency { get; set; } = null!;
    public TbPaymentTransaction? PaymentTransaction { get; set; }
    public TbPlanFeature? PlanFeature { get; set; }

    #region Relations Props
    public ICollection<TbAdCreative> Creatives { get; set; } = new List<TbAdCreative>();
    public ICollection<TbAdTargeting> Targetings { get; set; } = new List<TbAdTargeting>();
    public ICollection<TbAdMetric> Metrics { get; set; } = new List<TbAdMetric>();
    #endregion
}
