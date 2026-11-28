namespace FitFind.Domain.Entities.Billing;

public class TbPlanFeature : SharedKernelBaseTable
{
    public Guid PlanId { get; set; }
    public Guid FeatureId { get; set; }
    public int? LimitValue { get; set; }

    public TbSubscriptionPlan? Plan { get; set; }
    public TbFeature? Feature { get; set; }
}
