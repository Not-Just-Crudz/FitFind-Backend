namespace FitFind.Domain.Entities.Subscription.Plans;

public class TbPlanFeature : SharedKernelBaseTable
{
    public Guid PlanId { get; set; }
    public Guid FeatureId { get; set; }
    public decimal? LimitValue { get; set; }
    public Guid FeatureValueId { get; set; }

    public TbSubscriptionPlan? Plan { get; set; }
    public TbFeature? Feature { get; set; }
    public TbFeatureValue? FeatureValue { get; set; }
}
