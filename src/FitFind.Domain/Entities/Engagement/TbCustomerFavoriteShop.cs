using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

public class TbCustomerFavoriteShop : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid BusinessId { get; set; }

    public TbBusiness? Business { get; set; }
}
