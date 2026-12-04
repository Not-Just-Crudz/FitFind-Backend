using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Billing.Refund;

/// <summary>
/// Refund requested for a payment transaction, optionally linked to a delivery return.
/// </summary>
public class TbRefund : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid PaymentTransactionId { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid? DeliveryReturnId { get; set; }
    public decimal Amount { get; set; }

    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public PaymentProviderType Provider { get; set; } = PaymentProviderType.Unknown;
    public string? ProviderReference { get; set; }

    public string? Reason { get; set; }
    public string? FailureReason { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public TbCustomer Customer { get; set; } = null!;
    public TbPaymentTransaction? PaymentTransaction { get; set; }
    public TbCurrency Currency { get; set; } = null!;
    public TbDeliveryReturn? DeliveryReturn { get; set; }

    #region Relations Props
    public ICollection<TbRefundItem> Items { get; set; } = new List<TbRefundItem>();
    #endregion
}
