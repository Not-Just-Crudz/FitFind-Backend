using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Entities.Core.Product;

namespace FitFind.Domain.Entities.Engagement;

public class TbProductReview : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid ProductId { get; set; }
    public Guid PurchaseConfirmationItemId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Published;

    public TbProduct? Product { get; set; }
    public TbPurchaseConfirmationItem? PurchaseConfirmationItem { get; set; }
}
