using FitFind.Domain.Entities.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitFind.Infrastructure.Persistence.Configs.Support;

public sealed class SupportTicketAttachmentConfig : IEntityTypeConfiguration<TbSupportTicketAttachment>
{
    public void Configure(EntityTypeBuilder<TbSupportTicketAttachment> builder)
    {
        builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        builder.Property(e => e.FileReference).HasMaxLength(1000).IsRequired();
        builder.Property(e => e.ContentType).HasMaxLength(150).IsRequired();

        builder.
        HasOne(e => e.Message).
        WithMany(e => e.Attachments).
        HasForeignKey(e => e.MessageId).
        OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => e.MessageId, "IX_SupportTicketAttachments_MessageId");
    }
}
