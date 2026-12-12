namespace FitFind.Domain.Entities.Support;

/// <summary>
/// Feature Priority: P1
/// Stores attachments uploaded to a support ticket or message.
/// </summary>
public class TbSupportTicketAttachment : SharedKernelBaseTable
{
    public Guid? MessageId { get; set; }

    public string FileName { get; set; } = null!;
    public string FileReference { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSize { get; set; }

    public TbSupportTicketMessage? Message { get; set; }
}
