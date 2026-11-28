using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Core;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Delivery;

public class TbDeliveryOrder : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid? BranchId { get; set; }
    public DeliveryOrderStatus Status { get; set; } = DeliveryOrderStatus.Submitted;
    public decimal DeliveryFeeAmount { get; set; }
    public Guid CurrencyId { get; set; }
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public DateTime SubmittedAtUtc { get; set; }
    public Guid PaymentTransactionId { get; set; }
    public TbPaymentTransaction PaymentTransaction { get; set; } = new TbPaymentTransaction();
    public TbBranch? Branch { get; set; }
    public TbCurrency Currency { get; set; } = null!;
}
