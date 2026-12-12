using FitFind.Domain.Entities.Ads;

namespace FitFind.Domain.Entities.Subscription.Plans;

/// <summary>
/// Association of a feature, its limit, and its value with a subscription plan.
/// </summary>
public class TbPlanFeature : SharedKernelBaseTable
{
    public Guid PlanId { get; set; }
    public Guid FeatureId { get; set; }
    public decimal? LimitValue { get; set; }
    public Guid FeatureValueId { get; set; }

    public TbSubscriptionPlan? Plan { get; set; }
    public TbFeature? Feature { get; set; }
    public TbFeatureValue? FeatureValue { get; set; }
    public ICollection<TbAdCampaign> AdCampaigns { get; set; } = new List<TbAdCampaign>();
}
