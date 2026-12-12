using FitFind.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Accounting;

public sealed class FinancialDisbursementConfig : IEntityTypeConfiguration<TbFinancialDisbursement>
{
    public void Configure(EntityTypeBuilder<TbFinancialDisbursement> builder)
    {
        builder.ToTable(table =>
         {
             table.HasCheckConstraint("CK_FinancialDisbursements_Amount", "[Amount] >= 0");
         });

        builder.Property(e => e.Amount).HasPrecision(18, 2);
        builder.Property(e => e.DisbursementType).HasMaxLength(40);
        builder.Property(e => e.PaymentReference).HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(1000);

        builder.
        HasOne(e => e.JournalEntry).
        WithMany(e => e.FinancialDisbursements).
        HasForeignKey(e => e.JournalEntryId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.RecipientId, "IX_FinancialDisbursements_RecipientId");
        builder.HasIndex(e => e.Status, "IX_FinancialDisbursements_Status");
    }
}
