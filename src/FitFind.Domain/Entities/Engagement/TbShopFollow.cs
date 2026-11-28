using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Engagement;

public class TbShopFollow : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public Guid BusinessId { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public TbBusiness? Business { get; set; }
}
