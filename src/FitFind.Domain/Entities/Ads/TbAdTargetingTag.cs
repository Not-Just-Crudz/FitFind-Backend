using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Ads;

public class TbAdTargetingTag : SharedKernelBaseTable
{
    public Guid AdTargetingId { get; set; }
    public Guid ProductTagId { get; set; }

    #region Relations Props
    public TbAdTargeting? AdTargeting { get; set; }
    public TbProductTag? ProductTag { get; set; }
    #endregion
}
