using FitFind.Domain.Entities.Support;
using FitFind.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportTicketConfig : IEntityTypeConfiguration<TbSupportTicket>
{
    public void Configure(EntityTypeBuilder<TbSupportTicket> builder)
    {
        builder.Property(e => e.Subject).HasMaxLength(250).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(4000).IsRequired();
        builder.Property(e => e.Status).HasDefaultValue(SupportTicketStatus.Open);
        builder.Property(e => e.Priority).HasDefaultValue(SupportTicketPriority.Normal);
        builder.Property(e => e.Resolution).HasMaxLength(2000);

        builder.
        HasOne(e => e.Category).
        WithMany(e => e.Tickets).
        HasForeignKey(e => e.CategoryId).
        OnDelete(DeleteBehavior.Restrict);

        builder.
        HasOne(e => e.Business).
        WithMany(e => e.SupportTickets).
        HasForeignKey(e => e.BusinessId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.UserId, "IX_SupportTickets_UserId");
        builder.HasIndex(e => e.BusinessId, "IX_SupportTickets_BusinessId");
        builder.HasIndex(e => e.Status, "IX_SupportTickets_Status");
    }
}
