using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Engagement;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;

namespace FitFind.Domain.Entities.Purchase;

/// <summary>
/// Line item in a purchase confirmation with product and price snapshots captured at purchase time.
/// </summary>
public class TbSaleConfirmationItem : SharedKernelBaseTable
{
    public Guid PurchaseConfirmationId { get; set; }
    public Guid? ReservationItemId { get; set; }
    public Guid? DeliveryOrderItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public int QuantityPurchased { get; set; }
    public decimal UnitPriceSnapshot { get; set; }

    public TbSaleConfirmation? PurchaseConfirmation { get; set; }
    public TbReservationItem? ReservationItem { get; set; }
    public TbDeliveryOrderItem? DeliveryOrderItem { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
    #region Relations Props
    public ICollection<TbProductReview> ProductReviews { get; set; } = new List<TbProductReview>();
    #endregion
}
