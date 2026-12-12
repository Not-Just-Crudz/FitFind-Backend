using FitFind.Domain.Entities.Core.Product;
using FitFind.Domain.Entities.Purchase;

namespace FitFind.Domain.Entities.Delivery;

/// <summary>
/// Line item in a delivery order with product and price snapshots captured at order time.
/// </summary>
public class TbDeliveryOrderItem : SharedKernelBaseTable
{
    public Guid DeliveryOrderId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public string? SKUSnapshot { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
    #region Relations Props
    public ICollection<TbSaleConfirmationItem> PurchaseConfirmationItems { get; set; } = new List<TbSaleConfirmationItem>();
    public ICollection<TbDeliveryReturnItem> DeliveryReturnItems { get; set; } = new List<TbDeliveryReturnItem>();
    #endregion
}
