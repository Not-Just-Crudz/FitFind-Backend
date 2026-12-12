using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Entities.Subscription.Plans;

namespace FitFind.Domain.Entities.Subscription;

/// <summary>
/// Subscription purchased by a business for a subscription plan.
/// </summary>
public class TbBusinessSubscription : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public Guid PlanId { get; set; }
    public BusinessSubscriptionStatus Status { get; set; } = BusinessSubscriptionStatus.PendingPayment;
    public DateTime? StartedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public TbBusiness? Business { get; set; }
    public TbSubscriptionPlan? Plan { get; set; }

    public Guid PaymentTransactionId { get; set; }
    public TbPaymentTransaction PaymentTransaction { get; set; } = new TbPaymentTransaction();
    public ICollection<TbPaymentAllocation> PaymentAllocations { get; set; } = new List<TbPaymentAllocation>();
}
