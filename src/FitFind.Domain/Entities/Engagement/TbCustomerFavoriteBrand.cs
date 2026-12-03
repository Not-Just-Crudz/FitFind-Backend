namespace FitFind.Domain.Entities.Engagement;

public class TbCustomerFavoriteBrand : SharedKernelBaseTable
{
    public Guid CustomerUserId { get; set; }
    public string BrandName { get; set; } = null!;
}
