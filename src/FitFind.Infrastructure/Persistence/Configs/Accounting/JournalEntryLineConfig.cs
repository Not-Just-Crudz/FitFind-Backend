using FitFind.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Accounting;

public sealed class JournalEntryLineConfig : IEntityTypeConfiguration<TbJournalEntryLine>
{
    public void Configure(EntityTypeBuilder<TbJournalEntryLine> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_JournalEntryLines_Debit", "[Debit] >= 0");
            table.HasCheckConstraint("CK_JournalEntryLines_Credit", "[Credit] >= 0");
        });

        builder.Property(e => e.Debit).HasPrecision(18, 2);
        builder.Property(e => e.Credit).HasPrecision(18, 2);
        builder.Property(e => e.Description).HasMaxLength(500);

        builder.
        HasOne(e => e.JournalEntry).
        WithMany(e => e.Lines).
        HasForeignKey(e => e.JournalEntryId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Account).
        WithMany(e => e.JournalEntryLines).
        HasForeignKey(e => e.AccountId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Business).
        WithMany(e => e.JournalEntryLines).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.JournalEntryId, "IX_JournalEntryLines_JournalEntryId");
        builder.HasIndex(e => e.AccountId, "IX_JournalEntryLines_AccountId");
    }
}
