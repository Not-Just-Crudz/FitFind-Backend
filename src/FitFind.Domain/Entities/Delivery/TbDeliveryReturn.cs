using FitFind.Domain.Entities.Billing.Refund;
using FitFind.Domain.Entities.Merchant;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Delivery;

/// <summary>
/// Return request for a delivery order, including status and review details.
/// </summary>
public class TbDeliveryReturn : SharedKernelBaseTable
{
    public Guid DeliveryOrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? BranchId { get; set; }
    public DeliveryReturnStatus Status { get; set; } = DeliveryReturnStatus.Requested;
    public string Reason { get; set; } = null!;
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    #region Relations Props
    public TbDeliveryOrder? DeliveryOrder { get; set; }
    public TbBranch? Branch { get; set; }
    public ICollection<TbDeliveryReturnItem> Items { get; set; } = new List<TbDeliveryReturnItem>();
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
    #endregion
}
