namespace FitFind.Domain.Entities.Delivery;

public class TbDeliveryReturnItem : SharedKernelBaseTable
{
    public Guid DeliveryReturnId { get; set; }
    public Guid DeliveryOrderItemId { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }

    public TbDeliveryReturn? DeliveryReturn { get; set; }
    public TbDeliveryOrderItem? DeliveryOrderItem { get; set; }
}
