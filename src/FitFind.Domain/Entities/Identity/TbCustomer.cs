using FitFind.Domain.Entities.Billing.Refund;

namespace FitFind.Domain.Entities.Identity;

/// <summary>
/// Customer profile for a user. The primary key is the user's id (one-to-one child of TbUser).
/// </summary>
public class TbCustomer : SharedKernelBaseTable
{
    public Guid UserId { get; set; }

    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
}
