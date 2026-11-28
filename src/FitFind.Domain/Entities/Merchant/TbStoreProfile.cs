namespace FitFind.Domain.Entities.Merchant;

public class TbStoreProfile : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public string Slug { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }

    public TbBusiness? Business { get; set; }
}
