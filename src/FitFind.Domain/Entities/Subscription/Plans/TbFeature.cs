namespace FitFind.Domain.Entities.Billing;

public class TbFeature : SharedKernelBaseTable
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    public ICollection<TbPlanFeature> PlanFeatures { get; set; } = new List<TbPlanFeature>();
}
