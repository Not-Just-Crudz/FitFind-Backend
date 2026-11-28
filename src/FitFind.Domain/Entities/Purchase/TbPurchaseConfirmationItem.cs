using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;

namespace FitFind.Domain.Entities.Purchase;

public class TbPurchaseConfirmationItem : SharedKernelBaseTable
{
    public Guid PurchaseConfirmationId { get; set; }
    public Guid? ReservationItemId { get; set; }
    public Guid? DeliveryOrderItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public int QuantityPurchased { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public string CurrencyCode { get; set; } = null!;

    public TbPurchaseConfirmation? PurchaseConfirmation { get; set; }
    public TbReservationItem? ReservationItem { get; set; }
    public TbDeliveryOrderItem? DeliveryOrderItem { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
}
