using FitFind.Domain.Enums;

namespace FitFind.Domain.Entities.Support;

/// <summary>
/// Feature Priority: P2
/// Keeps an audit trail of support ticket status changes.
/// </summary>
public class TbSupportTicketStatusHistory : SharedKernelBaseTable
{
    public Guid TicketId { get; set; }

    public SupportTicketStatus? OldStatus { get; set; }
    public SupportTicketStatus NewStatus { get; set; }

    public Guid? ChangedBySupportAgentId { get; set; }
    public string? Note { get; set; }

    public DateTime ChangedAtUtc { get; set; }

    public TbSupportTicket? Ticket { get; set; }
}
