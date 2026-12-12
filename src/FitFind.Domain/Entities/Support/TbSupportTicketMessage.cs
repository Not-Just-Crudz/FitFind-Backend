namespace FitFind.Domain.Entities.Support;

/// <summary>
/// Feature Priority: P0 - MVP
/// Represents a message or reply within a support ticket.
/// </summary>
public class TbSupportTicketMessage : SharedKernelBaseTable
{
    public Guid TicketId { get; set; }
    public Guid SenderUserId { get; set; }

    public string Message { get; set; } = null!;

    #region Relations Props
    public TbSupportTicket? Ticket { get; set; }
    public ICollection<TbSupportTicketAttachment> Attachments { get; set; } = new List<TbSupportTicketAttachment>();
    #endregion
}
