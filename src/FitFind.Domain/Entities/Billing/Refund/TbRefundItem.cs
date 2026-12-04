namespace FitFind.Domain.Entities.Billing.Refund;

/// <summary>
/// Individual refunded amount belonging to a refund.
/// </summary>
public class TbRefundItem : SharedKernelBaseTable
{
    public Guid RefundId { get; set; }
    public decimal Amount { get; set; }

    public TbRefund? Refund { get; set; }
}
