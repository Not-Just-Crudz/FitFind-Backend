namespace FitFind.Domain.Entities.Subscription.Plans;

/// <summary>
/// Predefined value or option for a subscription feature.
/// </summary>
public class TbFeatureValue : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;
    public string? Desc { get; set; }

    #region Relations Props
    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
    #endregion
}
