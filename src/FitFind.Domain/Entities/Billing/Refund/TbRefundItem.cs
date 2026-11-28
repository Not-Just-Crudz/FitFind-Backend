namespace FitFind.Domain.Entities.Billing.Refund;

public class TbRefundItem : SharedKernelBaseTable
{
    public Guid RefundId { get; set; }
    public decimal Amount { get; set; }

    public TbRefund? Refund { get; set; }
}
