using FitFind.Domain.Entities.Billing.Refund;

namespace FitFind.Domain.Entities.Core;

public class TbCurrency : SharedKernelBaseTable
{
    public string Code { get; set; } = null!;
    public string? Name { get; set; }
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
}
