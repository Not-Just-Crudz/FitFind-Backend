using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

public class TbProductWatch : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid ProductVariantId { get; set; }

    public TbProductVariant? ProductVariant { get; set; }
}
