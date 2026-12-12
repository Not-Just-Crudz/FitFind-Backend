using FitFind.Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportTicketAssignmentConfig : IEntityTypeConfiguration<TbSupportTicketAssignment>
{
    public void Configure(EntityTypeBuilder<TbSupportTicketAssignment> builder)
    {
        builder.Property(e => e.Note).HasMaxLength(1000);

        builder.
        HasOne(e => e.Ticket).
        WithMany(e => e.Assignments).
        HasForeignKey(e => e.TicketId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.TicketId, "IX_SupportTicketAssignments_TicketId");
    }
}
