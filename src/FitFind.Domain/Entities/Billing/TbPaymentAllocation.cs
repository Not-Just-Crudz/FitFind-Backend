using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Subscription;

namespace FitFind.Domain.Entities.Billing;

/// <summary>
/// Allocates a payment transaction across the reservation, delivery order, or subscription it pays for.
/// </summary>
public class TbPaymentAllocation : SharedKernelBaseTable
{
    public Guid PaymentTransactionId { get; set; }
    public Guid? ReservationId { get; set; }
    public Guid? DeliveryOrderId { get; set; }
    public Guid? SubscriptionId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public TbPaymentTransaction? PaymentTransaction { get; set; }
    public TbReservation? Reservation { get; set; }
    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public TbBusinessSubscription? Subscription { get; set; }
}
