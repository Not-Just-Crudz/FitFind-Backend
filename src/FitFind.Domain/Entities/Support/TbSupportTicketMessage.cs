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

    public TbSupportTicket? Ticket { get; set; }
}
