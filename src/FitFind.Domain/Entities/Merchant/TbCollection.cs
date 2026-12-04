namespace FitFind.Domain.Entities.Merchant;

/// <summary>
/// Curated collection of products created by a business.
/// </summary>
public class TbCollection : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public TbBusiness? Business { get; set; }
}
