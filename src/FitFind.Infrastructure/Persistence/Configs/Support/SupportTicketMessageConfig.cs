using FitFind.Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportTicketMessageConfig : IEntityTypeConfiguration<TbSupportTicketMessage>
{
    public void Configure(EntityTypeBuilder<TbSupportTicketMessage> builder)
    {
        builder.Property(e => e.Message).HasMaxLength(4000).IsRequired();

        builder.
        HasOne(e => e.Ticket).
        WithMany(e => e.Messages).
        HasForeignKey(e => e.TicketId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.TicketId, "IX_SupportTicketMessages_TicketId");
    }
}
