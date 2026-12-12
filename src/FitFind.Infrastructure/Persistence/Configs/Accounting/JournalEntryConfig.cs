using FitFind.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Accounting;

public sealed class JournalEntryConfig : IEntityTypeConfiguration<TbJournalEntry>
{
    public void Configure(EntityTypeBuilder<TbJournalEntry> builder)
    {
        builder.Property(e => e.EntryNumber).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(1000);
        builder.Property(e => e.Status).HasMaxLength(30);

        builder.HasOne(e => e.Payment).
        WithMany(e => e.Payments).
        HasForeignKey(e => e.PaymentId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.ReversedEntry).
        WithMany(e => e.ReversedByEntries).
        HasForeignKey(e => e.ReversedEntryId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.EntryNumber, "UX_JournalEntries_EntryNumber").IsUnique();
        builder.HasIndex(e => e.EntryDate, "IX_JournalEntries_EntryDate");
    }
}
