using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

public class TbProductWatch : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid ProductVariantId { get; set; }

    #region Relations Props
    public TbProductVariant? ProductVariant { get; set; }
    #endregion
}
