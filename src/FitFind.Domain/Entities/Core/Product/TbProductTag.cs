using FitFind.Domain.Entities.Ads;

namespace FitFind.Domain.Entities.Core.Product;

public class TbProductTag : SharedKernelBaseTable
{
    public string Name { get; set; } = null!;

    #region Relations Props
    public ICollection<TbProductTagProduct> Products { get; set; } = new List<TbProductTagProduct>();
    public ICollection<TbAdTargetingTag> AdTargetings { get; set; } = new List<TbAdTargetingTag>();
    #endregion
}
