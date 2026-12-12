using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Entities.Ads;
using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Subscription.Plans;
using FitFind.Domain.Entities.Billing.Refund;

namespace FitFind.Domain.Entities.Core;

/// <summary>
/// Currency used across prices, payments, refunds, and advertising.
/// </summary>
public class TbCurrency : SharedKernelBaseTable
{
    public string Code { get; set; } = null!;
    public string? Name { get; set; }
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
    public ICollection<TbReservation> Reservations { get; set; } = new List<TbReservation>();
    public ICollection<TbDeliveryOrder> DeliveryOrders { get; set; } = new List<TbDeliveryOrder>();
    public ICollection<TbSubscriptionPlan> SubscriptionPlans { get; set; } = new List<TbSubscriptionPlan>();
    public ICollection<TbPaymentTransaction> PaymentTransactions { get; set; } = new List<TbPaymentTransaction>();
    public ICollection<TbAdMetric> AdMetrics { get; set; } = new List<TbAdMetric>();
    public ICollection<TbAdCampaign> AdCampaigns { get; set; } = new List<TbAdCampaign>();
    public ICollection<TbCommissionTransaction> CommissionTransactions { get; set; } = new List<TbCommissionTransaction>();
}
