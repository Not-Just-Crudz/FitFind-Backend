using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Accounting;

/// <summary>
/// An outgoing payment from FitFind to a seller or a customer.
/// RecipientId and SourceId are polymorphic references and intentionally have no foreign keys.
/// </summary>
public class TbFinancialDisbursement
{
    public Guid Id { get; set; }
    public FinancialRecipientType RecipientType { get; set; }
    public Guid RecipientId { get; set; }
    public decimal Amount { get; set; }
    public FinancialDisbursementType DisbursementType { get; set; }
    public FinancialDisbursementStatus Status { get; set; }
    public string? PaymentReference { get; set; }
    public Guid? JournalEntryId { get; set; }
    public FinancialSourceType SourceType { get; set; }
    public Guid SourceId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public TbJournalEntry? JournalEntry { get; set; }
}
