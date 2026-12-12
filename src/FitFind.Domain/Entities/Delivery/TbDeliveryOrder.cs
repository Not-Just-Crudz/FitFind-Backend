using FitFind.Domain.Entities.Accounting;
using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Purchase;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Delivery;

/// <summary>
/// Delivery order placed by a customer, including delivery details, totals, and status.
/// </summary>
public class TbDeliveryOrder : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? AddressId { get; set; }
    public DeliveryOrderStatus Status { get; set; } = DeliveryOrderStatus.Submitted;
    public decimal DeliveryFeeAmount { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public Guid CurrencyId { get; set; }
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public string RecipientName { get; set; }
    public string TrackingReference { get; set; }
    public string DeliveryProvider { get; set; }
    public DateTime SubmittedAtUtc { get; set; }
    public DateTime EstimatedDeliveredAtUtc { get; set; }
    public DateTime DeliveredAtUtc { get; set; }
    public Guid PaymentTransactionId { get; set; }
    public TbPaymentTransaction PaymentTransaction { get; set; } = new TbPaymentTransaction();
    public TbBranch? Branch { get; set; }
    public TbCurrency Currency { get; set; } = null!;
    #region Relations Props
    public ICollection<TbSaleConfirmation> PurchaseConfirmations { get; set; } = new List<TbSaleConfirmation>();
    public ICollection<TbDeliveryOrderItem> DeliveryOrderItems { get; set; } = new List<TbDeliveryOrderItem>();
    public ICollection<TbDeliveryReturn> DeliveryReturns { get; set; } = new List<TbDeliveryReturn>();
    public ICollection<TbPaymentAllocation> PaymentAllocations { get; set; } = new List<TbPaymentAllocation>();
    public ICollection<TbCommissionTransaction> CommissionTransactions { get; set; } = new List<TbCommissionTransaction>();
    #endregion
}
