using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Core.Product;

/// <summary>
/// Promotion applied to a product, such as a discount or buy-one-get-one offer.
/// </summary>
public class TbProductPromotion : SharedKernelBaseTable
{
    public Guid ProductId { get; set; }

    public PromotionType PromotionType { get; set; }
    public string PromoCode { get; set; } = null!;

    public decimal? PromotionValue { get; set; }

    public int? BuyQuantity { get; set; }
    public int? GetQuantity { get; set; }

    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }

    public PromotionStatus Status { get; set; } = PromotionStatus.Draft;

    public TbProduct? Product { get; set; }
}
