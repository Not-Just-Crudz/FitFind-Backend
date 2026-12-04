using FitFind.Domain.Entities.Billing.Refund;

namespace FitFind.Domain.Entities.Core;

/// <summary>
/// Currency used across prices, payments, refunds, and advertising.
/// </summary>
public class TbCurrency : SharedKernelBaseTable
{
    public string Code { get; set; } = null!;
    public string? Name { get; set; }
    public ICollection<TbRefund> Refunds { get; set; } = new List<TbRefund>();
}
