namespace FitFind.Domain.Entities.Core;

public class TbCurrency : SharedKernelBaseTable
{
    public string Code { get; set; } = null!;
    public string? Name { get; set; }
}
