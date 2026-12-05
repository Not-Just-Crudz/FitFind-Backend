using FitFind.Domain.Entities.Identity;
using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

/// <summary>
/// Shop saved as a favorite by a customer.
/// </summary>
public class TbCustomerFavoriteBusiness : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid BusinessId { get; set; }

    #region Relations Props
    public TbBusiness? Business { get; set; }
    public TbCustomer Customer { get; set; }

    #endregion
}
