using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

public class TbRecentlyViewedProduct : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid ProductId { get; set; }
    public DateTime ViewedAt { get; set; }

    public TbProduct? Product { get; set; }
}
