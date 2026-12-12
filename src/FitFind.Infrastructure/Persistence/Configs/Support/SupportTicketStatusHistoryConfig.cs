using FitFind.Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportTicketStatusHistoryConfig : IEntityTypeConfiguration<TbSupportTicketStatusHistory>
{
    public void Configure(EntityTypeBuilder<TbSupportTicketStatusHistory> builder)
    {
        builder.Property(e => e.Note).HasMaxLength(1000);

        builder.
        HasOne(e => e.Ticket).
        WithMany(e => e.StatusHistories).
        HasForeignKey(e => e.TicketId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.TicketId, "IX_SupportTicketStatusHistories_TicketId");
    }
}
