using FitFind.Domain.Entities.Merchant;

namespace FitFind.Domain.Entities.Accounting;

/// <summary>
/// A single debit or credit line of a journal entry. BusinessId is the optional seller dimension.
/// </summary>
public class TbJournalEntryLine : SharedKernelBaseTable
{
    public Guid JournalEntryId { get; set; }
    public Guid AccountId { get; set; }
    public Guid? BusinessId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }

    public TbJournalEntry JournalEntry { get; set; } = null!;
    public TbAccount Account { get; set; } = null!;
    public TbBusiness? Business { get; set; }
}
