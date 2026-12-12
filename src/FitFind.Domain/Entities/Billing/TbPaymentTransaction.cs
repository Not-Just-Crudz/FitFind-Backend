using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Entities.Ads;
using FitFind.Domain.Entities.Billing.Refund;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Reservation;
using FitFind.Domain.Entities.Subscription;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Billing;

/// <summary>
/// Payment made to or from the platform, including provider details, status, amount, and direction.
/// </summary>
public class TbPaymentTransaction : SharedKernelBaseTable
{
    public Guid? PayerUserId { get; set; }
    public Guid? BusinessId { get; set; }
    public string PaymentType { get; set; } = null!;
    public string PaymentMethod { get; set; } = null!;
    public PaymentDirectionType Direction { get; set; } = PaymentDirectionType.ToSite;
    public PaymentTransactionStatus Status { get; set; } = PaymentTransactionStatus.Initiated;
    public decimal Amount { get; set; }
    public Guid CurrencyId { get; set; }
    public PaymentProviderType Provider { get; set; } = PaymentProviderType.Unknown;
    public string? ProviderReference { get; set; }
    public string? FailureReason { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public TbBusiness? Business { get; set; }
    public TbCurrency Currency { get; set; } = null!;
    #region Relations Props
    public ICollection<TbJournalEntry> Payments { get; set; } = new List<TbJournalEntry>();
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
    public ICollection<TbDeliveryOrder> DeliveryOrders { get; set; } = new List<TbDeliveryOrder>();
    public ICollection<TbReservation> Reservations { get; set; } = new List<TbReservation>();
    public ICollection<TbPaymentAllocation> PaymentAllocations { get; set; } = new List<TbPaymentAllocation>();
    public ICollection<TbBusinessSubscription> BusinessSubscriptions { get; set; } = new List<TbBusinessSubscription>();
    public ICollection<TbAdCampaign> AdCampaigns { get; set; } = new List<TbAdCampaign>();
    public ICollection<TbCommissionTransaction> CommissionTransactions { get; set; } = new List<TbCommissionTransaction>();
    #endregion
}
