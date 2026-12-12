using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Shop followed by a customer.
/// </summary>
public class TbShopFollow : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid BusinessId { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    #region Relations Props
    public TbBusiness Business { get; set; }
    public TbCustomer Customer { get; set; }

    #endregion
}
