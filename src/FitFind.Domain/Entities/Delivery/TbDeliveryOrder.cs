using FitFind.Domain.Enums;
using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Delivery;

public class TbDeliveryOrder : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid? BranchId { get; set; }
    public DeliveryOrderStatus Status { get; set; } = DeliveryOrderStatus.Submitted;
    public decimal DeliveryFeeAmount { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string? CustomerNote { get; set; }
    public string? MerchantNote { get; set; }
    public DateTime SubmittedAtUtc { get; set; }

    public TbBranch? Branch { get; set; }
}
