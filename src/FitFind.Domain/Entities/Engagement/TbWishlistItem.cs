using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

public class TbWishlistItem : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid VariantId { get; set; }

    public TbProductVariant? Variant { get; set; }
}
