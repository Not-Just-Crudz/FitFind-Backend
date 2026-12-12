namespace FitFind.Domain.Entities.Support;

/// <summary>
/// Feature Priority: P1
/// Tracks the support agent assigned to a ticket.
/// </summary>
public class TbSupportTicketAssignment : SharedKernelBaseTable
{
    public Guid TicketId { get; set; }
    public Guid AssignedToSupportAgentId { get; set; }
    public Guid AssignedBySupportAgentId { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public string? Note { get; set; }

    public TbSupportTicket? Ticket { get; set; }
}
