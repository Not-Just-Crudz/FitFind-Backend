namespace FitFind.Domain.Entities.Merchant;

public class TbCollection : SharedKernelBaseTable
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public TbBusiness? Business { get; set; }
}
