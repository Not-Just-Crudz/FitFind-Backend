using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Delivery;
using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Accounting;

/// <summary>
/// Commission charged to a seller for a marketplace transaction.
/// </summary>
public class TbCommissionTransaction : SharedKernelBaseTable
{
    public decimal Amount { get; set; }
    public decimal CommissionRatePercentage { get; set; }
    public CommissionTransactionStatus Status { get; set; } = CommissionTransactionStatus.Pending;

    public Guid SellerId { get; set; }
    public Guid? BusinessId { get; set; }
    public Guid? DeliveryOrderId { get; set; }
    public Guid? PaymentTransactionId { get; set; }
    public Guid CurrencyId { get; set; }

    public DateTime OccurredAtUtc { get; set; }
    public DateTime? SettledAtUtc { get; set; }

    #region Relations Props

    public TbSeller Seller { get; set; } = null!;
    public TbBusiness? Business { get; set; }
    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public TbPaymentTransaction? PaymentTransaction { get; set; }
    public TbCurrency Currency { get; set; } = null!;

    #endregion

}
