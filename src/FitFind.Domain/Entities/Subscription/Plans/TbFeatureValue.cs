namespace FitFind.Domain.Entities.Subscription.Plans;

public class TbFeatureValue : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;
    public string? Desc { get; set; }

    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
}
