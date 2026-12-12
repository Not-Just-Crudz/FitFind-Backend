using FitFind.Domain.Entities.Billing;
using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Accounting;

/// <summary>
/// An accounting transaction. SourceId is a polymorphic reference and intentionally has no FK constraint.
/// </summary>
public class TbJournalEntry : SharedKernelBaseTable
{
    public string EntryNumber { get; set; } = null!;
    public JournalEntryType EntryType { get; set; }
    public FinancialSourceType SourceType { get; set; }
    public Guid SourceId { get; set; }
    public Guid? PaymentId { get; set; }
    public string? Description { get; set; }
    public DateTime EntryDate { get; set; }
    public JournalEntryStatus Status { get; set; }
    public Guid? ReversedEntryId { get; set; }

    #region Relations Props

    public TbPaymentTransaction? Payment { get; set; }
    public TbJournalEntry? ReversedEntry { get; set; }

    public ICollection<TbJournalEntry> ReversedByEntries { get; set; } = new List<TbJournalEntry>();
    public ICollection<TbJournalEntryLine> Lines { get; set; } = new List<TbJournalEntryLine>();
    public ICollection<TbFinancialDisbursement> FinancialDisbursements { get; set; } = new List<TbFinancialDisbursement>();

    #endregion

}
