using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

public class TbCustomerFavoriteShop : SharedKernelBaseTable
{
    public Guid CustomerId { get; set; }
    public Guid BusinessId { get; set; }

    #region Relations Props
    public TbBusiness? Business { get; set; }
    #endregion
}
