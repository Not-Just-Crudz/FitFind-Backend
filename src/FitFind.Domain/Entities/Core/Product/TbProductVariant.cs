namespace FitFind.Domain.Entities.Core.Product;

public class TbProductVariant : SharedKernelBaseTable
{
    public Guid ProductId { get; set; }
    public string? SKU { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }

    public bool IsActive { get; set; }

    public TbProduct? Product { get; set; }
}
