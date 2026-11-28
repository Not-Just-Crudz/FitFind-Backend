using FitFind.Domain.Entities.Core;

namespace FitFind.Domain.Entities.Delivery;

public class TbDeliveryOrderItem : SharedKernelBaseTable
{
    public Guid DeliveryOrderId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductNameSnapshot { get; set; } = null!;
    public string? VariantSnapshot { get; set; }
    public string? SKUSnapshot { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPriceSnapshot { get; set; }
    public string CurrencyCode { get; set; } = null!;

    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public TbProductVariant? ProductVariant { get; set; }
}
